using System.Net;
﻿using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;

/// <summary>
/// Defines the contract for communicating with the Gemini API to request structured JSON output.
/// </summary>
public interface IGeminiClient
{
    Task<T?> GenerateStructuredOutputAsync<T>(string model, string prompt, string systemInstruction) where T : class;
    Task<string> GenerateRawJsonAsync(string model, string prompt, string systemInstruction);
}

/// <summary>
/// Implements Gemini API communication using HttpClient and dynamic JSON Schema generation.
/// </summary>
public class GeminiApiClient : IGeminiClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    // Constructor with IConfiguration support
    public GeminiApiClient(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        
        // Try configuration first, then fall back to environment variable
        _apiKey = configuration["Gemini:ApiKey"] 
            ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY") 
            ?? throw new InvalidOperationException(
                "GEMINI_API_KEY not found. Set it in appsettings.json under 'Gemini:ApiKey' or as an environment variable.");
    }

    public async Task<T?> GenerateStructuredOutputAsync<T>(string model, string prompt, string systemInstruction) where T : class
    {
        var schema = CreateSchemaForType<T>();
        
        var requestPayload = new 
        {
            systemInstruction = new 
            { 
                parts = new[] { new { text = systemInstruction } } 
            },
            contents = new[]
            {
                new { role = "user", parts = new[] { new { text = prompt } } }
            },
            generationConfig = new
            {
                temperature = 0.0,
                responseMimeType = "application/json",
                responseSchema = schema
            }
        };

        // The key goes in a header, not the URL, so it never shows up in request logs
        var apiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";
        var jsonRequest = JsonSerializer.Serialize(requestPayload);

        // Gemini returns 503/429 when it is busy; retry a couple of times before giving up
        HttpResponseMessage response = null!;
        for (var attempt = 1; attempt <= 3; attempt++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);
            request.Headers.Add("x-goog-api-key", _apiKey);
            request.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
            response = await _httpClient.SendAsync(request);

            if (response.StatusCode is not (HttpStatusCode.ServiceUnavailable or HttpStatusCode.TooManyRequests) || attempt == 3)
                break;
            await Task.Delay(TimeSpan.FromSeconds(attempt * 2));
        }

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

    public async Task<string> GenerateRawJsonAsync(string model, string prompt, string systemInstruction)
    {
        var requestPayload = new 
        {
            systemInstruction = new 
            { 
                parts = new[] { new { text = systemInstruction } } 
            },
            contents = new[]
            {
                new { role = "user", parts = new[] { new { text = prompt } } }
            },
            generationConfig = new
            {
                temperature = 0.0,
                responseMimeType = "application/json"
            }
        };

        // The key goes in a header, not the URL, so it never shows up in request logs
        var apiUrl = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent";
        var jsonRequest = JsonSerializer.Serialize(requestPayload);

        // Gemini returns 503/429 when it is busy; retry a couple of times before giving up
        HttpResponseMessage response = null!;
        for (var attempt = 1; attempt <= 3; attempt++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);
            request.Headers.Add("x-goog-api-key", _apiKey);
            request.Content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
            response = await _httpClient.SendAsync(request);

            if (response.StatusCode is not (HttpStatusCode.ServiceUnavailable or HttpStatusCode.TooManyRequests) || attempt == 3)
                break;
            await Task.Delay(TimeSpan.FromSeconds(attempt * 2));
        }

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

        return rawJsonText ?? string.Empty;
    }
    
    // --- Utility to Create JSON Schema (Internal Helper) ---
    private class JsonSchemaProperty
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = string.Empty;
        
        [JsonPropertyName("description")]
        public string? Description { get; set; }
    }
    
    private class JsonSchema
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "object";
        
        [JsonPropertyName("properties")]
        public Dictionary<string, JsonSchemaProperty> Properties { get; set; } = new();
        
        [JsonPropertyName("required")]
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
            var jsonKey = char.ToLowerInvariant(prop.Name[0]) + prop.Name.Substring(1);
        
            // Handle Nullable types
            var propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;
        
            var jsonType = propType.Name.ToLower() switch
            {
                "string" => "string",
                "int32" or "int64" or "decimal" or "double" or "float" => "string",
                "boolean" => "boolean",
                _ => "string"
            };

            properties.Add(jsonKey, new JsonSchemaProperty 
            { 
                Type = jsonType, 
                Description = $"Value for {jsonKey}" 
            });
        
            required.Add(jsonKey); 
        }

        schema.Properties = properties;
        schema.Required = required;
        return schema;
    }
}