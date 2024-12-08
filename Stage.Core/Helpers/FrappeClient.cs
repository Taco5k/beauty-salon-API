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

    public static async Task PostCustomer(CustomerDTOFrappe frappeCustomer)
    {
        try
        {
            var url = $"{_baseUrl}/api/resource/Customer";

            var jsonContent = JsonSerializer.Serialize(frappeCustomer, _jsonOptions);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync(url, content); // Use POST for new customers

            if (!response.IsSuccessStatusCode)
            {
                // Handle existing customers with PUT if already exists
                var customerId = frappeCustomer.CustomerName.Replace(" ", "%20");
                var updateUrl = $"{url}/{customerId}";
                var updateResponse = await _client.PutAsync(updateUrl, content);

                updateResponse.EnsureSuccessStatusCode();
            }

            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            ErrResponseThrower.InternalServerErr("Failed to sync with the erp system");
        }
    }
    public static async Task PostItem(ItemDTOFrappe frappeItem)
    {
        try
        {
            var url = $"{_baseUrl}/api/resource/Item";

            var jsonContent = JsonSerializer.Serialize(frappeItem, _jsonOptions);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync(url, content); // Use POST for new customers

            if (!response.IsSuccessStatusCode)
            {
                // Handle existing customers with PUT if already exists
                var customerId = frappeItem.ItemName.Replace(" ", "%20");
                var updateUrl = $"{url}/{customerId}";
                var updateResponse = await _client.PutAsync(updateUrl, content);

                updateResponse.EnsureSuccessStatusCode();
            }

            response.EnsureSuccessStatusCode();
        }
        catch (Exception ex)
        {
            ErrResponseThrower.InternalServerErr("Failed to sync with the erp system");
        }
    }
}