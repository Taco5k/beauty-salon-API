using System.Data;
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
    
    private string? _cachedSchema = null;
    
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
        MasterDbContext context)
    {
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

            // 1. Generate SQL with conversation context
            var sqlQuery = await GenerateSql(userQuery, conversationHistory);
            
            // 2. Execute SQL
            using var reader = await ExecuteSql(sqlQuery);
            
            // 3. Convert to structured data
            var allData = ConvertDataReaderToList(reader);
            
            // 4. Summarize Data in Arabic
            var response = await SummarizeData(userQuery, allData, conversationHistory);
            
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
4. **ENUM VALUES**: When filtering by enum columns, ALWAYS use the numeric value from the enum definitions
   - Example: ""State"" = 0 (for PENDING), NOT ""State"" = 'PENDING'
5. **LIMIT CLAUSE**: 
   - ALWAYS add LIMIT to queries that return multiple rows
   - Maximum LIMIT is 100, but default to 10 for list queries
   - If user asks for ""first 100"" or any number > 100, use LIMIT 100
   - If user asks for ""top 5"" or ""أول 5"", use LIMIT 5
   - For COUNT queries, no LIMIT needed
6. **CONVERSATION CONTEXT**: Use previous messages to understand follow-up questions
   - ""والآن"" (and now), ""وماذا عن"" (what about), ""أيضاً"" (also) indicate follow-up
   - References like ""هم"" (them), ""ذلك"" (that) refer to previous query results
7. Map Arabic terms to table names and enums (see schema below)

**DATABASE SCHEMA:**
{_cachedSchema}
{conversationContext}

**EXAMPLE QUERIES:**
User: ""كم عدد العملاء؟""
SQL: SELECT COUNT(*) as ""Total"" FROM ""Customers""

User: ""أكثر 5 عملاء لديهم طلبات""
SQL: SELECT c.""Name"", COUNT(o.""Id"") as ""OrderCount"" FROM ""Customers"" c LEFT JOIN ""Orders"" o ON c.""Id"" = o.""CustomerId"" GROUP BY c.""Id"", c.""Name"" ORDER BY ""OrderCount"" DESC LIMIT 5

User: ""الحجوزات قيد الانتظار""
SQL: SELECT * FROM ""Reservations"" WHERE ""State"" = 0 ORDER BY ""Id"" DESC LIMIT 10

**FOLLOW-UP EXAMPLE:**
Previous: ""كم عدد العملاء؟"" → SELECT COUNT(*) FROM ""Customers""
Current: ""وكم منهم VIP؟"" (and how many are VIP?)
SQL: SELECT COUNT(*) as ""Total"" FROM ""Customers"" WHERE ""Type"" = 1
";
        
        var sqlModel = await _geminiClient.GenerateStructuredOutputAsync<SqlQueryModel>(
            model: "gemini-2.5-flash", 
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

    #region Data Summarization

    /// <summary>
    /// Summarizes query results using AI with conversation context and formats detailed data in text
    /// </summary>
    private async Task<ChatResponse> SummarizeData(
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
        
        // Prepare data for LLM (limit to first 10 for better context)
        var dataForSummary = allData.Take(10).ToList();
        var dataJson = JsonSerializer.Serialize(dataForSummary);
        
        // Add conversation context to summary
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
        
        var systemPrompt = @"
أنت محلل بيانات يلخص نتائج الاستعلامات بوضوح وإيجاز باللغة العربية.

**مهمتك:**
1. تحليل سؤال المستخدم والبيانات الخام المقدمة بصيغة JSON
2. كتابة استنتاج مفهوم للإنسان باللغة العربية (جملة أو جملتين)
3. استخراج القيمة الرقمية الأهم إن وجدت
4. إذا كانت هناك محادثة سابقة، استخدم السياق لتحسين الرد

**قواعد مهمة:**
- إذا كانت البيانات تحتوي على COUNT أو SUM، قم باستخراجها
- إذا كانت البيانات قائمة سجلات، اذكر عددها
- إذا لم يوجد رقم، استخدم ""N/A"" لحقل dataPoint
- يجب أن يكون dataPoint نصاً (STRING)
- عند وجود قائمة، اذكر أن البيانات التفصيلية متوفرة

**أمثلة:**
سؤال: ""كم عدد العملاء؟""
بيانات: [{""count"": 150}]
رد: {""conclusion"": ""يوجد 150 عميل في قاعدة البيانات."", ""dataPoint"": ""150"", ""dataLabel"": ""إجمالي العملاء""}

سؤال: ""أكثر 5 عملاء لديهم طلبات""
بيانات: [{""Name"": ""أحمد"", ""OrderCount"": 22}]
رد: {""conclusion"": ""العميل الأكثر نشاطاً هو أحمد بـ 22 طلباً. القائمة الكاملة متوفرة أدناه."", ""dataPoint"": ""22"", ""dataLabel"": ""أعلى عدد طلبات""}

**مهم:**
- كل النصوص بالعربية
- المبالغ بالدينار العراقي (IQD)
- JSON صالح فقط

أرجع: {""conclusion"": """", ""dataPoint"": """", ""dataLabel"": """"}
";
        
        var prompt = $"سؤال المستخدم: '{userQuery}'\n\nنتائج الاستعلام: {dataJson}\n\nإجمالي السجلات: {allData.Count}{contextSummary}";
        
        try
        {
            var summaryModel = await _geminiClient.GenerateStructuredOutputAsync<SummaryModel>(
                model: "gemini-2.5-flash", 
                prompt: prompt,
                systemInstruction: systemPrompt
            );
            
            if (summaryModel == null)
            {
                return new ChatResponse 
                { 
                    ResponseText = "وجدت بعض البيانات لكن لم أتمكن من إنشاء ملخص.",
                    DataForChart = null,
                    DetailedData = allData.Take(MaxDetailedRecords).ToList()
                };
            }

            var numericDataPoint = summaryModel.GetDataPointAsDecimal();

            var response = new ChatResponse
            {
                ResponseText = summaryModel.Conclusion,
                DetailedData = allData.Take(MaxDetailedRecords).ToList()
            };

            if (numericDataPoint.HasValue && !string.IsNullOrWhiteSpace(summaryModel.DataLabel))
            {
                response.DataForChart = new 
                { 
                    dataPoint = numericDataPoint.Value,
                    dataLabel = summaryModel.DataLabel 
                };
            }

            return response;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in SummarizeData: {ex.Message}");
            return new ChatResponse 
            { 
                ResponseText = "استرجعت البيانات لكن واجهت مشكلة في تلخيصها.",
                DataForChart = null,
                DetailedData = allData.Take(MaxDetailedRecords).ToList()
            };
        }
    }

    /// <summary>
    /// Converts IDataReader to list of dictionaries
    /// </summary>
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
    public async Task<PagedList<ConversationSummaryDto>> GetUserConversationsAsync(Guid userId, ConversationFilter filter)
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
            Messages = messageDtos,
            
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

    #endregion
}