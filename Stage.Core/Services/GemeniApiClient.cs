using System.Text;
using System.Text.Json;

/// <summary>
/// Defines the contract for communicating with the Gemini API to request structured JSON output.
/// </summary>
public interface IGeminiClient
{
    Task<T?> GenerateStructuredOutputAsync<T>(string model, string prompt, string systemInstruction) where T : class;
}

/// <summary>
/// Implements Gemini API communication using HttpClient and dynamic JSON Schema generation.
/// </summary>
public class GeminiApiClient(HttpClient httpClient) : IGeminiClient
{
    private readonly HttpClient _httpClient = httpClient;
    private readonly string _apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY") 
        ?? throw new InvalidOperationException("GEMINI_API_KEY environment variable not set.");

    public async Task<T?> GenerateStructuredOutputAsync<T>(string model, string prompt, string systemInstruction) where T : class
    {
        var schema = CreateSchemaForType<T>();
        
        var requestPayload = new 
        {
            contents = new[]
            {
                new { role = "user", parts = new[] { new { text = prompt } } }
            },
            config = new
            {
                systemInstruction = systemInstruction,
                temperature = 0.0,
                responseMimeType = "application/json",
                responseSchema = schema
            }
        };

        var apiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={_apiKey}";
        var jsonRequest = JsonSerializer.Serialize(requestPayload);
        
        var response = await _httpClient.PostAsync(
            apiUrl, 
            new StringContent(jsonRequest, Encoding.UTF8, "application/json")
        );

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Gemini API call failed with status {response.StatusCode}. Error: {errorContent}");
        }

        var jsonResponse = await response.Content.ReadAsStringAsync();
        var apiResponse = JsonSerializer.Deserialize<JsonDocument>(jsonResponse);
        
        var rawJsonText = apiResponse?
            .RootElement.GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text").GetString();

        if (string.IsNullOrWhiteSpace(rawJsonText))
        {
            return null; 
        }

        return JsonSerializer.Deserialize<T>(rawJsonText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
    
    // --- Utility to Create JSON Schema (Internal Helper) ---
    private class JsonSchemaProperty
    {
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
    
    private class JsonSchema
    {
        public string Type { get; set; } = "object";
        public Dictionary<string, JsonSchemaProperty> Properties { get; set; } = new();
        public List<string> Required { get; set; } = new();
    }

    private JsonSchema CreateSchemaForType<T>() where T : class
    {
        var schema = new JsonSchema();
        var properties = new Dictionary<string, JsonSchemaProperty>();
        var required = new List<string>();

        var type = typeof(T);
        foreach (var prop in type.GetProperties())
        {
            var jsonKey = prop.Name; 
            var jsonType = prop.PropertyType.Name.ToLower() switch
            {
                "string" => "string",
                "int32" or "int64" or "decimal" => "number",
                "boolean" => "boolean",
                _ => "string"
            };

            properties.Add(jsonKey, new JsonSchemaProperty { Type = jsonType, Description = $"Value for {jsonKey}" });
            required.Add(jsonKey); 
        }

        schema.Properties = properties;
        schema.Required = required;
        return schema;
    }
}