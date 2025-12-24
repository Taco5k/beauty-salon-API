using System.Data;
using System.Text.Json;
using Stage.Core.Helpers;
using Stage.Core.Models.DTOs.ChatBot;

public class DataChatService
{
    private readonly IGeminiClient _geminiClient;
    private readonly IDbExecutor _dbExecutor;
    private readonly ISchemaExtractor _schemaExtractor;
    
    private string? _cachedSchema = null;
    
    public DataChatService(
        IGeminiClient geminiClient, 
        IDbExecutor dbExecutor, 
        ISchemaExtractor schemaExtractor)
    {
        _geminiClient = geminiClient;
        _dbExecutor = dbExecutor;
        _schemaExtractor = schemaExtractor;
    }
    
    public async Task<ChatResponse> GetStatisticsResponse(string userQuery)
    {
        try
        {
            if (string.IsNullOrEmpty(_cachedSchema))
            {
                _cachedSchema = await _schemaExtractor.GetDatabaseSchemaContextAsync();
                if (string.IsNullOrEmpty(_cachedSchema))
                {
                     throw new Exception("Failed to retrieve database schema context.");
                }
            }

            // 1. Generate SQL
            var sqlQuery = await GenerateSql(userQuery);
            
            // 2. Execute SQL
            using var reader = await ExecuteSql(sqlQuery);
            
            // 3. Summarize Data in Arabic
            return await SummarizeData(userQuery, reader);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing request: {ex.Message}");
            return new ChatResponse 
            {
                ResponseText = "عذراً، حدث خطأ ولا يمكنني معالجة هذا الطلب الآن.",
                DataForChart = null
            };
        }
    }

    private async Task<string> GenerateSql(string userQuery)
    {
        var systemPrompt = $@"
You are a PostgreSQL SQL query generator for a data dashboard.
The user will ask questions in Arabic, but you must generate SQL queries in English.

**CRITICAL RULES:**
1. ONLY generate SELECT queries - never INSERT, UPDATE, DELETE, DROP, ALTER, etc.
2. Use the EXACT table and column names from the schema (they are case-sensitive)
3. ALWAYS wrap table and column names in double quotes: ""Customers"", ""Id"", ""CustomerName""
4. **ENUM VALUES**: When filtering by enum columns, ALWAYS use the numeric value from the enum definitions
   - Example: ""State"" = 0 (for PENDING), NOT ""State"" = 'PENDING'
   - Example: ""Type"" = 1 (for VIP), NOT ""Type"" = 'VIP'
5. Map Arabic user terms to actual table names and enum values:
   - 'عملاء' or 'الزبائن' or 'زبون' → ""Customers""
   - 'مستخدمين' or 'مستخدم' → ""Users""
   - 'طلبات' or 'طلب' → ""Orders""
   - 'حجوزات' or 'حجز' → ""Reservations""
   - 'قيد الانتظار' or 'منتظر' → State = 0 (PENDING)
   - 'ملغى' or 'ملغي' → State = 102 or 12 (CANCELED - check context)
   - 'مكتمل' or 'منتهي' → State = 10 or 100 (COMPLETED/DONE - check context)
   - 'VIP' or 'مميز' → Type = 1
   - 'عادي' → Type = 0 (REGULAR)
6. Return a valid SqlQueryModel JSON object

**DATABASE SCHEMA:**
{_cachedSchema}

**EXAMPLE QUERIES:**
User (Arabic): ""كم عدد العملاء؟""
SQL: SELECT COUNT(*) as ""Total"" FROM ""Customers""

User (Arabic): ""الحجوزات قيد الانتظار""
SQL: SELECT * FROM ""Reservations"" WHERE ""State"" = 0 LIMIT 10

User (Arabic): ""كم عدد العملاء المميزين؟""
SQL: SELECT COUNT(*) as ""Total"" FROM ""Customers"" WHERE ""Type"" = 1

User (Arabic): ""السلات المكتملة""
SQL: SELECT * FROM ""Carts"" WHERE ""State"" = 10 LIMIT 10

User (Arabic): ""الحجوزات الملغاة""
SQL: SELECT * FROM ""Reservations"" WHERE ""State"" = 102 LIMIT 10
";
        
        var sqlModel = await _geminiClient.GenerateStructuredOutputAsync<SqlQueryModel>(
            model: "gemini-2.5-flash", 
            prompt: $"سؤال المستخدم: '{userQuery}'",
            systemInstruction: systemPrompt
        );
        
        if (sqlModel == null || !sqlModel.SqlQuery.Trim().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Generated query must be a SELECT statement.");
        }
        
        Console.WriteLine($"Generated SQL: {sqlModel.SqlQuery}");
        return sqlModel.SqlQuery;
    }
    
    private async Task<IDataReader> ExecuteSql(string sqlQuery)
    {
        return await _dbExecutor.ExecuteReaderAsync(sqlQuery);
    }
    
    private async Task<ChatResponse> SummarizeData(string userQuery, IDataReader dataReader)
    {
        var dataJson = ConvertDataReaderToJson(dataReader);
        
        if (dataJson == "[]" || string.IsNullOrWhiteSpace(dataJson))
        {
            return new ChatResponse 
            { 
                ResponseText = "لم يتم العثور على بيانات تطابق استفسارك.",
                DataForChart = null 
            };
        }
        
        var systemPrompt = @"
أنت محلل بيانات يلخص نتائج الاستعلامات بوضوح وإيجاز باللغة العربية.

**مهمتك:**
1. تحليل سؤال المستخدم والبيانات الخام المقدمة بصيغة JSON
2. كتابة استنتاج مفهوم للإنسان باللغة العربية (جملة أو جملتين)
3. استخراج القيمة الرقمية الأهم إن وجدت
4. تقديم تسمية واضحة لتلك القيمة باللغة العربية

**قواعد مهمة لحقل dataPoint:**
- إذا كانت البيانات تحتوي على COUNT أو SUM أو قيمة رقمية واحدة، قم باستخراجها
- إذا كانت البيانات عبارة عن قائمة سجلات، قم باستخراج عدد السجلات
- إذا لم يوجد رقم ذو معنى، استخدم النص ""N/A"" لحقل dataPoint
- يجب أن يكون حقل dataPoint نصاً (STRING) وليس رقماً
- قم دائماً بتضمين dataLabel لشرح ما يمثله الرقم

**أمثلة:**
سؤال المستخدم: ""كم عدد العملاء؟""
البيانات: [{""count"": 150}]
الرد: {""conclusion"": ""يوجد 150 عميل في قاعدة البيانات."", ""dataPoint"": ""150"", ""dataLabel"": ""إجمالي العملاء""}

سؤال المستخدم: ""اعرض جميع المستخدمين""
البيانات: [{""Id"": 1, ""Name"": ""أحمد""}, {""Id"": 2, ""Name"": ""سارة""}]
الرد: {""conclusion"": ""تم العثور على 2 مستخدم في النظام."", ""dataPoint"": ""2"", ""dataLabel"": ""إجمالي المستخدمين""}

سؤال المستخدم: ""أسماء العملاء""
البيانات: [{""Name"": ""شركة ABC""}, {""Name"": ""شركة XYZ""}]
الرد: {""conclusion"": ""تم استرجاع أسماء عميلين."", ""dataPoint"": ""2"", ""dataLabel"": ""العملاء المعثور عليهم""}

**مهم جداً:**
- يجب أن تكون جميع النصوص في حقل conclusion باللغة العربية
- يجب أن تكون جميع التسميات في حقل dataLabel باللغة العربية
- استخدم الأرقام العربية الهندية (١٢٣) أو الأرقام الغربية (123) حسب السياق
- عند ذكر المبالغ المالية، استخدم العملة العراقية: دينار عراقي أو IQD
- الرد يجب أن يكون بصيغة JSON صالحة فقط

أرجع فقط JSON صالحاً: {""conclusion"": """", ""dataPoint"": """", ""dataLabel"": """"}
";
        
        var prompt = $"سؤال المستخدم الأصلي: '{userQuery}'\n\nنتائج الاستعلام (JSON): {dataJson}";
        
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
                    ResponseText = "وجدت بعض البيانات لكن لم أتمكن من إنشاء ملخص. يرجى إعادة صياغة سؤالك.",
                    DataForChart = null 
                };
            }

            var numericDataPoint = summaryModel.GetDataPointAsDecimal();

            var response = new ChatResponse
            {
                ResponseText = summaryModel.Conclusion
            };

            if (numericDataPoint.HasValue && !string.IsNullOrWhiteSpace(summaryModel.DataLabel))
            {
                response.DataForChart = new 
                { 
                    dataPoint = numericDataPoint.Value,
                    dataLabel = summaryModel.DataLabel 
                };
            }
            else
            {
                response.DataForChart = null;
            }

            return response;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in SummarizeData: {ex.Message}");
            return new ChatResponse 
            { 
                ResponseText = $"استرجعت البيانات لكن واجهت مشكلة في تلخيصها. النتيجة الخام: {dataJson}",
                DataForChart = null 
            };
        }
    }

    private static string ConvertDataReaderToJson(IDataReader reader)
    {
        var results = new List<Dictionary<string, object>>();
        while (reader.Read())
        {
            var row = new Dictionary<string, object>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row.Add(reader.GetName(i), reader.IsDBNull(i) ? (object)"NULL" : reader.GetValue(i)); 
            }
            results.Add(row);
        }
        return JsonSerializer.Serialize(results.Take(5).ToList()); 
    }
}