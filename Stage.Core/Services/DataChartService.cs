using System.Data;
using System.Text.Json;
using Stage.Core.Helpers; // Assuming these are your utility classes
using Stage.Core.Models.DTOs.ChatBot; // Assuming your DTOs are here
using Microsoft.Extensions.Configuration; // Already used for DI




public class DataChatService(
    IGeminiClient geminiClient, 
    IDbExecutor dbExecutor, 
    ISchemaExtractor schemaExtractor)
{
    private readonly IGeminiClient _geminiClient = geminiClient;
    private readonly IDbExecutor _dbExecutor = dbExecutor;
    private readonly ISchemaExtractor _schemaExtractor = schemaExtractor;
    
    private string? _cachedSchema = null;
    
    // --- FULL ENDPOINT LOGIC ---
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
            
            // 3. Summarize Data
            return await SummarizeData(userQuery, reader);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error processing request: {ex.Message}");
            return new ChatResponse 
            {
                ResponseText = "Sorry, I encountered an error and cannot process that request right now.",
                DataForChart = null
            };
        }
    }

    private async Task<string> GenerateSql(string userQuery)
    {
        var systemPrompt = $@"
            You are a secure, read-only SQL generator for a data dashboard. 
            Your only goal is to convert the user's question into a single, valid SQL SELECT query based on the schema provided. 
            Do NOT include any commands other than SELECT. 
            
            **Database Schema:** {_cachedSchema}
            
            Return ONLY a valid JSON object matching the SqlQueryModel structure: {{ ""SqlQuery"": """", ""Description"": """" }}.
        ";
        
        var sqlModel = await _geminiClient.GenerateStructuredOutputAsync<SqlQueryModel>(
            model: "gemini-2.5-flash", 
            prompt: $"Generate SQL for this request: '{userQuery}'",
            systemInstruction: systemPrompt
        );
        
        // Validation: Must be a SELECT query
        if (sqlModel == null || !sqlModel.SqlQuery.Trim().StartsWith("SELECT", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("LLM generated an invalid or unsafe SQL query.");
        }
        
        return sqlModel.SqlQuery;
    }
    
    private async Task<IDataReader> ExecuteSql(string sqlQuery)
    {
        return await _dbExecutor.ExecuteReaderAsync(sqlQuery);
    }
    
  private async Task<ChatResponse> SummarizeData(string userQuery, IDataReader dataReader)
{
    var dataJson = ConvertDataReaderToJson(dataReader);
    
    // Check if we have any data
    if (dataJson == "[]" || string.IsNullOrWhiteSpace(dataJson))
    {
        return new ChatResponse 
        { 
            ResponseText = "No data found matching your query.",
            DataForChart = null 
        };
    }
    
    var systemPrompt = @"
You are a data analyst who summarizes query results clearly and concisely.

**YOUR TASK:**
1. Analyze the user's question and the raw JSON data provided
2. Write a human-readable conclusion (1-2 sentences)
3. Extract the most important numeric value if one exists
4. Provide a clear label for that value

**IMPORTANT RULES FOR DATA POINT:**
- If the data contains a COUNT, SUM, or single numeric value, extract it
- If the data is a list of records, extract the count of records
- If NO meaningful number exists, use the string ""N/A"" for dataPoint
- The dataPoint field must be a STRING (not a number type)
- Always include the dataLabel to explain what the number represents

**EXAMPLES:**
User Query: ""How many customers?""
Data: [{""count"": 150}]
Response: {""conclusion"": ""There are 150 customers in the database."", ""dataPoint"": ""150"", ""dataLabel"": ""Total Customers""}

User Query: ""List all users""
Data: [{""Id"": 1, ""Name"": ""John""}, {""Id"": 2, ""Name"": ""Jane""}]
Response: {""conclusion"": ""Found 2 users in the system."", ""dataPoint"": ""2"", ""dataLabel"": ""Total Users""}

User Query: ""Show customer names""
Data: [{""Name"": ""ABC Corp""}, {""Name"": ""XYZ Inc""}]
Response: {""conclusion"": ""Retrieved 2 customer names."", ""dataPoint"": ""2"", ""dataLabel"": ""Customers Found""}

Return ONLY valid JSON matching: {""conclusion"": """", ""dataPoint"": """", ""dataLabel"": """"}";
    
    var prompt = $"User Question: '{userQuery}'\n\nQuery Results (JSON): {dataJson}";
    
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
                ResponseText = "I found some data but couldn't generate a summary. Please try rephrasing your question.",
                DataForChart = null 
            };
        }

        // Convert DataPoint string to decimal for chart
        var numericDataPoint = summaryModel.GetDataPointAsDecimal();

        var response = new ChatResponse
        {
            ResponseText = summaryModel.Conclusion
        };

        // Only include chart data if we have a valid numeric value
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
            ResponseText = $"I retrieved the data but had trouble summarizing it. Raw result: {dataJson}",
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
                // Ensure null values are handled for JSON serialization
                row.Add(reader.GetName(i), reader.IsDBNull(i) ? (object)"NULL" : reader.GetValue(i)); 
            }
            results.Add(row);
        }
        // Limit to 5 rows to save tokens for the LLM context
        return JsonSerializer.Serialize(results.Take(5).ToList()); 
    }
}