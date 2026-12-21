using System.Data;
using System.Reflection;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Stage.Core.Data;
using Stage.Core.Extensions;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs.ChatBot;
using Stage.Core.Models.Entities;

namespace Stage.Core.Services;

public class DataChatService
{
    private readonly IGeminiClient _geminiClient;
    private readonly IDbExecutor _dbExecutor;
    private readonly ISchemaExtractor _schemaExtractor;
    private readonly MasterDbContext _context;
    private readonly string _model;

    private string? _cachedSchema = null;
    private string? _cachedEnums = null;

    // Maximum records to return in detailed data
    private const int MaxDetailedRecords = 10;

    // Maximum messages to include in context (to control token usage)
    private const int MaxContextMessages = 10;

    // Maximum messages to store per conversation
    private const int MaxMessagesPerConversation = 50;

    public DataChatService(
        IGeminiClient geminiClient,
        IDbExecutor dbExecutor,
        ISchemaExtractor schemaExtractor,
        MasterDbContext context,
        IConfiguration configuration)
    {
        // Google retires Gemini models often, so the model name comes from config
        _model = configuration["Gemini:Model"] is { Length: > 0 } model ? model : "gemini-3.5-flash-lite";
        _geminiClient = geminiClient;
        _dbExecutor = dbExecutor;
        _schemaExtractor = schemaExtractor;
        _context = context;
    }

    #region Main Query Processing

    /// <summary>
    /// Main method to process user queries with conversation context
    /// </summary>
    public async Task<ChatResponse> GetStatisticsResponse(string userQuery, Guid userId, Guid? conversationId = null)
    {
        if (string.IsNullOrWhiteSpace(userQuery))
        {
            throw new ArgumentException("User query cannot be empty.");
        }

        try
        {
            // Get or create conversation
            Guid activeConversationId;
            List<ConversationMessage> conversationHistory;

            if (conversationId.HasValue && conversationId.Value != Guid.Empty)
            {
                // Continue existing conversation
                var conversation = await _context.Conversations
                    .FirstOrDefaultAsync(c => c.Id == conversationId.Value && c.UserId == userId && !c.IsDeleted);

                if (conversation == null)
                {
                    throw new UnauthorizedAccessException("Conversation not found or access denied.");
                }

                activeConversationId = conversationId.Value;

                // Get recent messages for context
                conversationHistory = await _context.ConversationMessages
                    .Where(m => m.ConversationId == activeConversationId)
                    .OrderByDescending(m => m.Timestamp)
                    .Take(MaxContextMessages)
                    .OrderBy(m => m.Timestamp)
                    .ToListAsync();
            }
            else
            {
                // Create new conversation
                var newConversation = new Conversation
                {
                    UserId = userId,
                    CreatedAt = DateTime.UtcNow,
                    LastMessageAt = DateTime.UtcNow
                };

                _context.Conversations.Add(newConversation);
                await _context.SaveChangesAsync();

                activeConversationId = newConversation.Id;
                conversationHistory = new List<ConversationMessage>();
            }

            // Add user message to conversation
            var userMessage = new ConversationMessage
            {
                ConversationId = activeConversationId,
                Role = "user",
                Content = userQuery,
                Timestamp = DateTime.UtcNow
            };

            _context.ConversationMessages.Add(userMessage);

            // Update conversation metadata
            var conv = await _context.Conversations.FindAsync(activeConversationId);
            if (conv != null)
            {
                conv.LastMessageAt = DateTime.UtcNow;
                conv.MessageCount++;

                // Auto-generate title from first user message
                if (conv.MessageCount == 1)
                {
                    conv.Title = userQuery.Length > 50
                        ? userQuery.Substring(0, 47) + "..."
                        : userQuery;
                }
            }

            await _context.SaveChangesAsync();

            // Load schema if not cached
            if (string.IsNullOrEmpty(_cachedSchema))
            {
                _cachedSchema = await _schemaExtractor.GetDatabaseSchemaContextAsync();
                if (string.IsNullOrEmpty(_cachedSchema))
                {
                    throw new Exception("Failed to retrieve database schema context.");
                }
            }

            // Load enums if not cached
            if (string.IsNullOrEmpty(_cachedEnums))
            {
                _cachedEnums = GetAllEnumsAsJson();
            }

            // 1. Generate SQL with conversation context
            var sqlQuery = await GenerateSql(userQuery, conversationHistory);

            // 2. Execute SQL
            using var reader = await ExecuteSql(sqlQuery);

            // 3. Convert to structured data
            var allData = ConvertDataReaderToList(reader);

            // 4. Translate and Summarize Data in one AI call (OPTIMIZED)
            var response = await TranslateAndSummarizeData(userQuery, allData, conversationHistory);

            // 5. Add assistant response to conversation
            var assistantMessage = new ConversationMessage
            {
                ConversationId = activeConversationId,
                Role = "assistant",
                Content = response.ResponseText,
                ExecutedQuery = sqlQuery,
                DetailedDataJson = response.DetailedData != null
                    ? JsonSerializer.Serialize(response.DetailedData)
                    : null,
                DataForChartJson = response.DataForChart != null
                    ? JsonSerializer.Serialize(response.DataForChart)
                    : null,
                Timestamp = DateTime.UtcNow
            };

            _context.ConversationMessages.Add(assistantMessage);

            // Update conversation
            if (conv != null)
            {
                conv.LastMessageAt = DateTime.UtcNow;
                conv.MessageCount++;
            }

            await _context.SaveChangesAsync();

            // 6. Set conversation metadata in response
            response.ConversationId = activeConversationId.ToString();
            response.MessageCount = await _context.ConversationMessages
                .CountAsync(m => m.ConversationId == activeConversationId);
            response.ExecutedQuery = sqlQuery;

            return response;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing request: {ex.Message}");
            throw;
        }
    }

    #endregion

    #region SQL Generation and Execution

    /// <summary>
    /// Generates SQL query using AI with conversation context
    /// </summary>
    private async Task<string> GenerateSql(string userQuery, List<ConversationMessage> conversationHistory)
    {
        // Build conversation context for better SQL generation
        var conversationContext = "";
        if (conversationHistory.Count > 0)
        {
            conversationContext = "\n\n**سياق المحادثة السابقة:**\n";
            foreach (var msg in conversationHistory)
            {
                conversationContext += $"{msg.Role}: {msg.Content}\n";
                if (!string.IsNullOrEmpty(msg.ExecutedQuery) && msg.Role == "assistant")
                {
                    conversationContext += $"  SQL: {msg.ExecutedQuery}\n";
                }
            }

            conversationContext += "\n**السؤال الحالي:**\n";
        }

        var systemPrompt = $@"
You are a PostgreSQL SQL query generator for a data dashboard.
The user will ask questions in Arabic, but you must generate SQL queries in English.

**CRITICAL RULES:**
1. ONLY generate SELECT queries - never INSERT, UPDATE, DELETE, DROP, ALTER, etc.
2. Use the EXACT table and column names from the schema (they are case-sensitive)
3. ALWAYS wrap table and column names in double quotes: ""Customers"", ""Id"", ""CustomerName""
4. **COLUMN SELECTION**: 
   - NEVER use SELECT * - always specify relevant columns explicitly
   - Exclude system columns: CreatedAt, UpdatedAt, DeletedAt, IsDeleted, CreatorId, Serial
   - Focus on meaningful columns: Names, IDs, State, DateStart, DateEnd, Amounts
   - Maximum 6-8 columns per query
5. **ENUM VALUES**: When filtering by enum columns, ALWAYS use the numeric value from the enum definitions
   - Example: ""State"" = 0 (for PENDING), NOT ""State"" = 'PENDING'
6. **LIMIT CLAUSE**: 
   - ALWAYS add LIMIT to queries that return multiple rows
   - Maximum LIMIT is 100, but default to 10 for list queries
   - If user asks for ""first 100"" or any number > 100, use LIMIT 100
   - If user asks for ""top 5"" or ""أول 5"", use LIMIT 5
   - For COUNT queries, no LIMIT needed
7. **CONVERSATION CONTEXT**: Use previous messages to understand follow-up questions
   - ""والآن"" (and now), ""وماذا عن"" (what about), ""أيضاً"" (also) indicate follow-up
   - References like ""هم"" (them), ""ذلك"" (that) refer to previous query results
8. Map Arabic terms to table names and enums (see schema below)

**IMPORTANT BUSINESS LOGIC - INVOICES (فواتير):**
When the user asks about ""فواتير"" (invoices), they are referring to Carts with ANY of these states:
- UNPAID (3)
- INVOICE (4)
- COMPLETED_BY_PARTIAL_PAYMENTS (8)
- COMPLETED (10)

Example queries for فواتير:
- ""كم عدد الفواتير؟"" → SELECT COUNT(*) FROM ""Carts"" WHERE ""State"" IN (3, 4, 8, 10)
- ""الفواتير المكتملة"" → SELECT * FROM ""Carts"" WHERE ""State"" = 10 LIMIT 10
- ""الفواتير غير المدفوعة"" → SELECT * FROM ""Carts"" WHERE ""State"" = 3 LIMIT 10
- ""جميع الفواتير"" → SELECT * FROM ""Carts"" WHERE ""State"" IN (3, 4, 8, 10) LIMIT 10

CartState Enum for reference:
- PENDING = 0
- PROCESSING = 2
- UNPAID = 3 ← فاتورة
- INVOICE = 4 ← فاتورة
- COMPLETED_BY_PARTIAL_PAYMENTS = 8 ← فاتورة
- COMPLETED = 10 ← فاتورة
- CANCELED = 12

ReservationState Enum for reference (""Reservations"".""State""):
- PENDING = 0, WAITING = 2, PROCESSING = 4
- DONE = 100 ← حجز مكتمل
- CANCELED = 102
- CONFIRMED = 1000, REACHED = 1002, REACHED_LATE = 1004, NOT_REACHED = 1006

**DATABASE SCHEMA:**
{_cachedSchema}
{conversationContext}

**EXAMPLE QUERIES:**
User: ""كم عدد العملاء؟""
SQL: SELECT COUNT(*) as ""Total"" FROM ""Customers""

User: ""أكثر 5 عملاء لديهم طلبات""
SQL: SELECT c.""Name"", COUNT(o.""Id"") as ""OrderCount"" FROM ""Customers"" c LEFT JOIN ""Orders"" o ON c.""Id"" = o.""CustomerId"" GROUP BY c.""Id"", c.""Name"" ORDER BY ""OrderCount"" DESC LIMIT 5

User: ""الحجوزات قيد الانتظار""
SQL: SELECT r.""Id"", c.""Name"" as ""CustomerName"", r.""DateStart"", r.""DateEnd"", r.""State"" FROM ""Reservations"" r JOIN ""Customers"" c ON r.""CustomerId"" = c.""Id"" WHERE r.""State"" = 0 AND r.""IsDeleted"" = FALSE ORDER BY r.""Id"" DESC LIMIT 10

User: ""حجوزات الزبون أحمد""
SQL: SELECT r.""Id"", r.""DateStart"", r.""DateEnd"", r.""State"", r.""Duration"" FROM ""Reservations"" r JOIN ""Customers"" c ON r.""CustomerId"" = c.""Id"" WHERE c.""Name"" ILIKE 'أحمد' AND r.""IsDeleted"" = FALSE LIMIT 10

**FOLLOW-UP EXAMPLE:**
Previous: ""كم عدد العملاء؟"" → SELECT COUNT(*) FROM ""Customers""
Current: ""وكم منهم VIP؟"" (and how many are VIP?)
SQL: SELECT COUNT(*) as ""Total"" FROM ""Customers"" WHERE ""Type"" = 1
";

        var sqlModel = await _geminiClient.GenerateStructuredOutputAsync<SqlQueryModel>(
            model: _model,
            prompt: $"{userQuery}",
            systemInstruction: systemPrompt
        );

        if (sqlModel == null || !sqlModel.SqlQuery.Trim().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Generated query must be a SELECT statement.");
        }

        // Enforce maximum LIMIT of 100
        var sql = EnforceLimitConstraint(sqlModel.SqlQuery);

        Console.WriteLine($"Generated SQL: {sql}");
        return sql;
    }

    /// <summary>
    /// Enforces LIMIT constraints on SQL queries
    /// </summary>
    private string EnforceLimitConstraint(string sqlQuery)
    {
        var upperSql = sqlQuery.ToUpper();

        // If it's a COUNT query, no limit needed
        if (upperSql.Contains("COUNT("))
        {
            return sqlQuery;
        }

        // Check if LIMIT exists
        if (upperSql.Contains("LIMIT"))
        {
            var limitIndex = upperSql.LastIndexOf("LIMIT");
            var afterLimit = sqlQuery.Substring(limitIndex + 5).Trim();
            var limitValueStr = new string(afterLimit.TakeWhile(char.IsDigit).ToArray());

            if (int.TryParse(limitValueStr, out var limitValue) && limitValue > 100)
            {
                return sqlQuery.Substring(0, limitIndex) + "LIMIT 100";
            }

            return sqlQuery;
        }

        // No LIMIT - add default
        return sqlQuery.TrimEnd(';') + " LIMIT 10";
    }

    /// <summary>
    /// Executes SQL query against database
    /// </summary>
    private async Task<IDataReader> ExecuteSql(string sqlQuery)
    {
        return await _dbExecutor.ExecuteReaderAsync(sqlQuery);
    }

    #endregion

    #region Data Translation and Formatting

    /// <summary>
    /// Gets all enums in the project as JSON string
    /// </summary>
    private string GetAllEnumsAsJson()
    {
        var enums = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(type => type.IsEnum)
            .Select(type => new
            {
                Name = type.Name,
                Values = Enum.GetValues(type)
                    .Cast<Enum>()
                    .Select(value => new
                    {
                        Name = value.ToString(),
                        Value = Convert.ToInt32(value)
                    })
                    .ToList()
            })
            .ToList();

        return JsonSerializer.Serialize(enums);
    }

    #endregion

    #region Data Summarization (OPTIMIZED - Combined Translation + Summary)

    /// <summary>
    /// Translates data to Arabic and summarizes in ONE AI call
    /// </summary>
   /// <summary>
/// Translates data to Arabic and summarizes in ONE AI call
/// </summary>
/// <summary>
/// Translates data to Arabic and summarizes in ONE AI call
/// </summary>
/// <summary>
/// Translates data to Arabic and summarizes in ONE AI call
/// </summary>
/// <summary>
/// Translates data to Arabic and summarizes in ONE AI call
/// </summary>
private async Task<ChatResponse> TranslateAndSummarizeData(
    string userQuery, 
    List<Dictionary<string, object>> allData,
    List<ConversationMessage> conversationHistory)
{
    if (allData.Count == 0)
    {
        return new ChatResponse 
        { 
            ResponseText = "لم يتم العثور على بيانات تطابق استفسارك.",
            DataForChart = null
        };
    }
    
    // Convert UTC dates to Iraq time before sending to AI
    var dataForProcessing = allData.Take(MaxDetailedRecords).Select(row =>
    {
        var newRow = new Dictionary<string, object>();
        foreach (var kvp in row)
        {
            newRow[kvp.Key] = ConvertDateTimeToIraqTime(kvp.Value);
        }
        return newRow;
    }).ToList();
    
    var dataJson = JsonSerializer.Serialize(dataForProcessing);
    
    // Add conversation context
    var contextSummary = "";
    if (conversationHistory.Count > 0)
    {
        contextSummary = "\n\n**المحادثة السابقة:**\n";
        var recentMessages = conversationHistory.TakeLast(4).ToList();
        foreach (var msg in recentMessages)
        {
            contextSummary += $"{msg.Role}: {msg.Content.Substring(0, Math.Min(100, msg.Content.Length))}\n";
        }
    }
    
    var systemPrompt = $@"
أنت محلل بيانات ذكي يقوم بمهمتين في نفس الوقت:
1. ترجمة أسماء الأعمدة من الإنجليزية إلى العربية وترجمة قيم الـ enums
2. تلخيص البيانات بوضوح وإيجاز باللغة العربية

**خطوات عملك:**
أولاً: ترجمة البيانات
- ترجم جميع أسماء الأعمدة من الإنجليزية إلى العربية
- للأعمدة من نوع enum (مثل State, Status, Type)، استبدل القيمة الرقمية بالنص العربي المقابل
- احتفظ بجميع القيم الأخرى كما هي (التواريخ، الأسماء، المعرفات، الأرقام)
- **التواريخ والأوقات مُحوّلة بالفعل إلى التوقيت العراقي - اعرضها بصيغة مقروءة بالعربية**
- Duration دائماً بالدقائق - ترجمها إلى ""المدة (دقائق)""
- **CRITICAL: أزل جميع أعمدة المعرفات (Id, GUIDs) من البيانات المترجمة - المستخدم لا يحتاجها**

ثانياً: تحليل وتلخيص البيانات
- اكتب استنتاجاً واضحاً باللغة العربية (جملة أو جملتين)
- استخرج القيمة الرقمية الأهم إن وجدت
- إذا كانت هناك محادثة سابقة، استخدم السياق لتحسين الرد
- **لا تذكر المعرفات أو GUIDs في الاستنتاج**

**IMPORTANT BUSINESS LOGIC - INVOICES (فواتير):**
عندما تتعامل مع بيانات Carts حيث State يساوي (3, 4, 8, 10)، فهذه تُعتبر ""فواتير"":
- State = 3 (UNPAID) → ""فاتورة غير مدفوعة""
- State = 4 (INVOICE) → ""فاتورة""
- State = 8 (COMPLETED_BY_PARTIAL_PAYMENTS) → ""فاتورة مكتملة بدفعات جزئية""
- State = 10 (COMPLETED) → ""فاتورة مكتملة""

States أخرى للـ Carts (ليست فواتير):
- State = 0 (PENDING) → ""قيد الانتظار""
- State = 2 (PROCESSING) → ""قيد المعالجة""
- State = 12 (CANCELED) → ""ملغية""

**ENUM DEFINITIONS:**
{_cachedEnums}

**COMMON COLUMN TRANSLATIONS:**
- Id → **احذفه من النتائج** (REMOVE THIS COLUMN)
- Name → الاسم
- CustomerName → اسم الزبون
- DateStart → تاريخ البدء
- DateEnd → تاريخ الانتهاء
- State → الحالة
- Status → الحالة
- Duration → المدة (دقائق)
- Type → النوع
- Amount → المبلغ
- Total → الإجمالي
- Count → العدد
- Phone → الهاتف
- Email → البريد الإلكتروني
- Address → العنوان
- City → المدينة
- Price → السعر
- OrderCount → عدد الطلبات

**تنسيق التواريخ والأوقات:**
- التواريخ مُعطاة بالتوقيت العراقي بالفعل
- اعرضها بصيغة مقروءة بالعربية، مثال: ""3:15 مساءً"" أو ""10:30 صباحاً""
- للتواريخ الكاملة: ""25 آب 2025، 3:15 مساءً""
- استخدم صيغة 12 ساعة (صباحاً/مساءً) وليس 24 ساعة

**قواعد مهمة:**
- إذا كانت البيانات تحتوي على COUNT أو SUM، قم باستخراجها
- إذا كانت البيانات قائمة سجلات، اذكر عددها
- إذا لم يوجد رقم، استخدم ""N/A"" لحقل dataPoint
- يجب أن يكون dataPoint نصاً (STRING)
- عند وجود قائمة، اذكر أن البيانات التفصيلية متوفرة
- عند ذكر المدة، اذكر أنها بالدقائق
- المبالغ بالدينار العراقي (IQD)
- **احذف أي عمود يحتوي على GUID أو معرفات فريدة من translatedData**

**حالات خاصة يجب الانتباه لها:**
- إذا كان سؤال المستخدم عن (أغلى / أعلى / أكبر / أقل / أرخص):
  - ابحث عن عمود يحتوي على السعر مثل: Price, Amount, Total
  - إذا كانت نتيجة الاستعلام تحتوي على سجل واحد:
    - اعتبر أن هذا السجل هو النتيجة المطلوبة
    - استخرج قيمة السعر كـ dataPoint
    - اشرح في conclusion أن هذا هو (أغلى / أرخص) عنصر مع ذكر التاريخ إن وجد

**مثال:**
Input Data: [{{""Id"": ""099da345-43ee-401a-8bcc-fbd3e290095f"", ""CustomerName"": ""أحمد"", ""DateStart"": ""25 آب 2025، 1:15 مساءً"", ""State"": 0, ""Duration"": 120}}]

Expected Output (لاحظ أن Id تم حذفه والتاريخ مقروء):
{{
  ""conclusion"": ""تم العثور على حجز واحد للعميل أحمد يبدأ الساعة 1:15 مساءً ومدته 120 دقيقة وحالته قيد الانتظار."",
  ""dataPoint"": ""1"",
  ""dataLabel"": ""عدد الحجوزات"",
  ""translatedData"": [
    {{
      ""اسم الزبون"": ""أحمد"",
      ""تاريخ البدء"": ""25 آب 2025، 1:15 مساءً"",
      ""الحالة"": ""قيد الانتظار"",
      ""المدة (دقائق)"": 120
    }}
  ]
}}

**IMPORTANT OUTPUT FORMAT:**
{{
  ""conclusion"": ""your Arabic summary"",
  ""dataPoint"": ""numeric value or N/A"",
  ""dataLabel"": ""Arabic label"",
  ""translatedData"": [array of translated objects with Arabic keys - NO IDs or GUIDs, dates in readable Arabic format]
}}
";
    
    var prompt = $"سؤال المستخدم: '{userQuery}'\n\nالبيانات الخام: {dataJson}\n\nإجمالي السجلات: {allData.Count}{contextSummary}";
    
    try
    {
        // Get raw JSON response
        var rawJson = await _geminiClient.GenerateRawJsonAsync(
            model: _model, 
            prompt: prompt,
            systemInstruction: systemPrompt
        );

        // Parse the JSON manually
        using var doc = JsonDocument.Parse(rawJson);
        var root = doc.RootElement;

        var conclusion = root.GetProperty("conclusion").GetString() ?? "تم استرجاع البيانات.";
        var dataPoint = root.GetProperty("dataPoint").GetString() ?? "N/A";
        var dataLabel = root.GetProperty("dataLabel").GetString() ?? "";

        // Parse translatedData array
        List<Dictionary<string, object>>? translatedDataList = null;
        if (root.TryGetProperty("translatedData", out var translatedDataElement) && 
            translatedDataElement.ValueKind == JsonValueKind.Array)
        {
            translatedDataList = new List<Dictionary<string, object>>();
            
            foreach (var item in translatedDataElement.EnumerateArray())
            {
                var dict = new Dictionary<string, object>();
                
                foreach (var property in item.EnumerateObject())
                {
                    var value = ConvertJsonElement(property.Value);
                    
                    // Additional filter: skip if value looks like a GUID
                    if (value is string strValue && IsGuid(strValue))
                    {
                        continue; // Skip GUID values
                    }
                    
                    dict[property.Name] = value;
                }
                
                translatedDataList.Add(dict);
            }
        }

        // Parse dataPoint as decimal
        decimal? numericDataPoint = null;
        if (!string.IsNullOrWhiteSpace(dataPoint) && dataPoint != "N/A")
        {
            if (decimal.TryParse(dataPoint, out var result))
            {
                numericDataPoint = result;
            }
        }

        var response = new ChatResponse
        {
            ResponseText = conclusion,
            DetailedData = translatedDataList ?? dataForProcessing
        };

        if (numericDataPoint.HasValue && !string.IsNullOrWhiteSpace(dataLabel))
        {
            response.DataForChart = new 
            { 
                dataPoint = numericDataPoint.Value,
                dataLabel = dataLabel
            };
        }

        return response;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error in TranslateAndSummarizeData: {ex.Message}");
        return new ChatResponse 
        { 
            ResponseText = "استرجعت البيانات لكن واجهت مشكلة في معالجتها.",
            DataForChart = null,
            DetailedData = dataForProcessing
        };
    }
}

/// <summary>
/// Converts UTC datetime strings to Iraq time (UTC+3) in human-readable format
/// </summary>
private static object ConvertDateTimeToIraqTime(object value)
{
    if (value == null || value.ToString() == "NULL")
        return value;

    var strValue = value.ToString();
    
    // Try to parse as DateTime
    if (DateTime.TryParse(strValue, null, System.Globalization.DateTimeStyles.RoundtripKind, out var dateTime))
    {
        // Convert from UTC to Iraq time (UTC+3)
        var iraqTime =  dateTime.AddHours(3);
            
        
        // Format in Arabic-friendly readable format
        var hour = iraqTime.Hour;
        var minute = iraqTime.Minute;
        var period = hour >= 12 ? "مساءً" : "صباحاً";
        
        // Convert to 12-hour format
        var hour12 = hour == 0 ? 12 : (hour > 12 ? hour - 12 : hour);
        
        // Format: "25 آب 2025، 3:15 مساءً"
        var monthNames = new[] { "", "كانون الثاني", "شباط", "آذار", "نيسان", "أيار", "حزيران", 
                                "تموز", "آب", "أيلول", "تشرين الأول", "تشرين الثاني", "كانون الأول" };
        
        return $"{iraqTime.Day} {monthNames[iraqTime.Month]} {iraqTime.Year}، {hour12}:{minute:D2} {period}";
    }
    
    return value;
}

private static object ConvertJsonElement(JsonElement element)
{
    return element.ValueKind switch
    {
        JsonValueKind.String => element.GetString() ?? string.Empty,
        JsonValueKind.Number => element.TryGetInt32(out var intVal) ? intVal : (object)element.GetDecimal(),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.Null => "NULL",
        _ => element.ToString()
    };
}



private static bool IsGuid(string value)
{
    return Guid.TryParse(value, out _);
}


    private static List<Dictionary<string, object>> ConvertDataReaderToList(IDataReader reader)
    {
        var results = new List<Dictionary<string, object>>();
        while (reader.Read())
        {
            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                var value = reader.IsDBNull(i) ? null : reader.GetValue(i);
                row.Add(reader.GetName(i), value ?? "NULL");
            }

            results.Add(row);
        }

        return results;
    }

    #endregion

    #region Conversation Management

    /// <summary>
    /// Get all conversations for a user
    /// </summary>
    public async Task<PagedList<ConversationSummaryDto>> GetUserConversationsAsync(Guid userId,
        ConversationFilter filter)
    {
        var conversations = await _context.Conversations
            .Where(c => c.UserId == userId && !c.IsDeleted)
            .OrderByDescending(c => c.LastMessageAt)
            .Take(20)
            .Select(c => new ConversationSummaryDto
            {
                Id = c.Id.ToString(),
                Title = c.Title ?? "محادثة جديدة",
                MessageCount = c.MessageCount,
                CreatedAt = c.CreatedAt,
                LastMessageAt = c.LastMessageAt,
                LatestMessage = c.Messages
                    .OrderByDescending(m => m.Timestamp)
                    .Select(m => m.Content)
                    .FirstOrDefault() ?? ""
            })
            .Paginate(filter);


        return conversations;
    }

    /// <summary>
    /// Get conversation details with messages
    /// </summary>
    public async Task<ConversationDetailDto?> GetConversationDetailAsync(Guid conversationId, Guid userId)
    {
        var conversation = await _context.Conversations
            .FirstOrDefaultAsync(c => c.Id == conversationId && c.UserId == userId && !c.IsDeleted);

        if (conversation == null)
        {
            return null;
        }

        var messages = await _context.ConversationMessages
            .Where(m => m.ConversationId == conversationId)
            .OrderBy(m => m.Timestamp)
            .Take(50)
            .ToListAsync();

        var messageDtos = messages.Select(m => new MessageDto
        {
            Role = m.Role,
            Content = m.Content,
            Timestamp = m.Timestamp,
            ExecutedQuery = m.ExecutedQuery,
            DetailedData = !string.IsNullOrEmpty(m.DetailedDataJson)
                ? JsonSerializer.Deserialize<List<Dictionary<string, object>>>(m.DetailedDataJson)
                : null,
            DataForChart = !string.IsNullOrEmpty(m.DataForChartJson)
                ? JsonSerializer.Deserialize<object>(m.DataForChartJson)
                : null
        }).ToList();

        return new ConversationDetailDto
        {
            Id = conversation.Id.ToString(),
            Title = conversation.Title ?? "محادثة جديدة",
            MessageCount = conversation.MessageCount,
            CreatedAt = conversation.CreatedAt,
            LastMessageAt = conversation.LastMessageAt,
            Messages = messageDtos
        };
    }

    /// <summary>
    /// Delete a conversation (soft delete)
    /// </summary>
    public async Task<bool> DeleteConversationAsync(Guid conversationId, Guid userId)
    {
        var conversation = await _context.Conversations
            .FirstOrDefaultAsync(c => c.Id == conversationId && c.UserId == userId);

        if (conversation == null)
        {
            return false;
        }

        conversation.IsDeleted = true;
        await _context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Update conversation title
    /// </summary>
    public async Task<bool> UpdateConversationTitleAsync(Guid conversationId, Guid userId, string newTitle)
    {
        if (string.IsNullOrWhiteSpace(newTitle))
        {
            throw new ArgumentException("Title cannot be empty.");
        }

        var conversation = await _context.Conversations
            .FirstOrDefaultAsync(c => c.Id == conversationId && c.UserId == userId && !c.IsDeleted);

        if (conversation == null)
        {
            return false;
        }

        conversation.Title = newTitle.Length > 200 ? newTitle.Substring(0, 197) + "..." : newTitle;
        await _context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Get user chatbot usage statistics
    /// </summary>
    public async Task<ChatBotStatsDto> GetUserStatsAsync(Guid userId)
    {
        var totalConversations = await _context.Conversations
            .CountAsync(c => c.UserId == userId && !c.IsDeleted);

        var totalMessages = await _context.ConversationMessages
            .Where(m => m.Conversation!.UserId == userId && !m.Conversation.IsDeleted)
            .CountAsync();

        var lastActivity = await _context.Conversations
            .Where(c => c.UserId == userId && !c.IsDeleted)
            .OrderByDescending(c => c.LastMessageAt)
            .Select(c => c.LastMessageAt)
            .FirstOrDefaultAsync();

        var averageMessagesPerConversation = totalConversations > 0
            ? (double)totalMessages / totalConversations
            : 0;

        return new ChatBotStatsDto
        {
            TotalConversations = totalConversations,
            TotalMessages = totalMessages,
            AverageMessagesPerConversation = Math.Round(averageMessagesPerConversation, 2),
            LastActivity = lastActivity
        };
    }
}
#endregion
