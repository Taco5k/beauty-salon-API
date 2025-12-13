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
        
        var systemPrompt = @"
            You are a statistician and clear communicator. 
            Analyze the user's original query and the provided raw JSON data.
            Create a concise, human-readable conclusion.
            Extract the primary data point and label if available.
            Return ONLY a valid JSON object matching the SummaryModel structure: {{ ""Conclusion"": """", ""DataPoint"": 0.0, ""DataLabel"": """" }}.
        ";
        
        var prompt = $"Original Request: '{userQuery}'. Raw Data: '{dataJson}'";
        
        var summaryModel = await _geminiClient.GenerateStructuredOutputAsync<SummaryModel>(
            model: "gemini-2.5-flash", 
            prompt: prompt,
            systemInstruction: systemPrompt
        );
        
        if (summaryModel == null)
        {
            return new ChatResponse { ResponseText = "Sorry, I could not generate a clear summary from the data.", DataForChart = null };
        }

        var data = new ChatResponse
        {
            ResponseText = summaryModel.Conclusion
        };
        data.DataForChart = new 
        { 
            summaryModel.DataPoint, 
            summaryModel.DataLabel 
        };
        return data;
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