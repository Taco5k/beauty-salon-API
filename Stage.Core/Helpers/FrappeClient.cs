#define SYNC_ON

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Stage.Core.Models.DTOs;

namespace Stage.Core.Helpers;

public static class FrappeClient
{
    private static readonly HttpClient _client = new HttpClient();
    private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower // Use camelCase for snake_case mapping
    };
    
    private static string _baseUrl;
    private static string _key;
    private static string _secret;

    public static void Init(string baseUrl, string key, string secret)
    {
        _baseUrl = baseUrl;
        _key = key;
        _secret = secret;
        
        var token = $"{_key}:{_secret}";
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("token", token);
    }

    public static async Task TestToken()
    {
#if SYNC_OFF
        return;
#endif        
        try
        {
            var url = $"{_baseUrl}/api/method/frappe.auth.get_logged_user"; // Test endpoint

            // Include both API Key and API Secret in the Authorization header
            var token = $"{_key}:{_secret}";
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("token", token);

            var response = await _client.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Token is valid. Logged-in user: {result}");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Token validation failed. Status Code: {response.StatusCode}. Error: {error}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error testing token: {ex.Message}");
        }
    }

    public static async Task<string> Sync(object frappeForm, string frappeResourceName, string? id = null)
    {
#if SYNC_OFF
        return "";
#endif        
        try
        {
            var url = $"{_baseUrl}/api/resource/{frappeResourceName}";
            if (!string.IsNullOrEmpty(id))
            {
                // Append the ID for PUT requests
                url = $"{url}/{id}";
            }

            var jsonContent = JsonSerializer.Serialize(frappeForm, _jsonOptions);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            HttpResponseMessage response;

            if (string.IsNullOrEmpty(id))
            {
                // POST for creating new resource
                response = await _client.PostAsync(url, content);
            }
            else
            {
                // PUT for updating existing resource
                response = await _client.PutAsync(url, content);
            }

            response.EnsureSuccessStatusCode();

            // Parse the response to extract the "name" field
            var responseString = await response.Content.ReadAsStringAsync();
            var responseJson = JsonSerializer.Deserialize<JsonElement>(responseString);
            var doctypeId = responseJson.GetProperty("data").GetProperty("name").GetString();

            return doctypeId; // Return the Doctype ID
        }
        catch (Exception ex)
        {
            ErrResponseThrower.InternalServerErr("Failed to sync with the ERP system");
            throw;
        }
    }

    public static async Task PostInvoice(CartDTOFrappeInvoice frappeForm)
    {
#if SYNC_OFF
        return;
#endif        
        try
        {
            //var url = $"{_baseUrl}/api/resource/Sales Invoice"; // Endpoint for Sales Invoice
            var url = $"{_baseUrl}/api/method/super.super.api.create_invoice"; // Endpoint for Sales Invoice

            // Serialize the invoice DTO
            var jsonContent = JsonSerializer.Serialize(frappeForm, _jsonOptions);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // Send the POST request
            var response = await new HttpClient().PostAsync(url, content);

            // Ensure the request was successful
            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating invoice: {ex.Message}");
            ErrResponseThrower.InternalServerErr("Failed to create the invoice in Frappe");
            throw;
        }
    }


    public static async Task Submit(string doctype, string docName)
    {
#if SYNC_OFF
    return;
#endif
        try
        {
            // Define the URL for the submit method in Frappe
            var url = $"{_baseUrl}/api/resource/{doctype}/{docName}";

            // Construct the payload for submission (Frappe API requires `action: 'submit'`)
            var payload = new
            {
                action = "submit"
            };

            var jsonContent = JsonSerializer.Serialize(payload, _jsonOptions);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // Send a POST request to trigger the submission
            var response = await _client.PutAsync(url, content);

            // Ensure the request was successful
            response.EnsureSuccessStatusCode();

            // Parse the response to confirm submission
            var responseString = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Successfully submitted {doctype}: {docName}. Response: {responseString}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error submitting {doctype} {docName}: {ex.Message}");
            ErrResponseThrower.InternalServerErr($"Failed to submit {doctype}: {docName} in Frappe");
            throw;
        }
    }

}