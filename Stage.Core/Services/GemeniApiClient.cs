using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration; // Necessary for IConfiguration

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
public class GeminiApiClient : IGeminiClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GeminiApiClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration.GetValue<string>("Gemini:ApiKey")
                  ?? throw new InvalidOperationException(
                      "Gemini API key is missing. Set 'Gemini:ApiKey' in configuration.");
    }


    public async Task<T?> GenerateStructuredOutputAsync<T>(string model, string prompt, string systemInstruction) where T : class
    {
        var schema = CreateSchemaForType<T>();
        
        // --- FIX: The request structure is updated here ---
        var requestPayload = new 
        {
            contents = new[]
            {
                // 1. Add System Instruction as a separate role="system" part
                new { role = "system", parts = new[] { new { text = systemInstruction } } },
                
                // 2. Add the User Prompt
                new { role = "user", parts = new[] { new { text = prompt } } }
            },
            
            // 3. Configuration must be under 'generationConfig' (not 'config')
            generationConfig = new // <--- FIX: Renamed from 'config'
            {
                temperature = 0.0,
                responseMimeType = "application/json",
                responseSchema = schema
            }
        };
        // -----------------------------------------------------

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
        
        // --- FIX: Use System.Text.Json to properly parse the JSON string response (text field) ---
        var apiResponse = JsonSerializer.Deserialize<JsonDocument>(jsonResponse);
        
        var rawJsonText = apiResponse?
            .RootElement.GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text").GetString();

        if (string.IsNullOrWhiteSpace(rawJsonText))
        {
            // If the model returns valid JSON, it's wrapped in a text property. 
            // If it returns an empty part, handle it gracefully.
            return null; 
        }

        // The text property contains the raw JSON structure matching the schema.
        return JsonSerializer.Deserialize<T>(rawJsonText, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
    
    // --- Utility to Create JSON Schema (Internal Helper) ---
    // (Classes and method logic remain the same, as they are correct)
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
                _ => "string" // Default to string if type is unrecognized (e.g. DateTime)
            };

            properties.Add(jsonKey, new JsonSchemaProperty { Type = jsonType, Description = $"Value for {jsonKey}" });
            required.Add(jsonKey); 
        }

        schema.Properties = properties;
        schema.Required = required;
        return schema;
    }
}