using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ShippingGateway.Application.DTOs;

namespace ShippingGateway.Web.Services;

public class ShipmentService
{
    private readonly HttpClient _httpClient;
    private string? _authToken;

    public ShipmentService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> LoginAsync(string username, string password)
    {
        var loginRequest = new { Username = username, Password = password };
        var content = new StringContent(JsonSerializer.Serialize(loginRequest), Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync("/api/auth/login", content);
        
        if (response.IsSuccessStatusCode)
        {
            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            _authToken = result?.Token;
            
            if (!string.IsNullOrEmpty(_authToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _authToken);
                return true;
            }
        }
        
        return false;
    }

    public async Task<CreateShipmentResponse?> CreateShipmentAsync(CreateShipmentRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/shipments", request);
        
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync<CreateShipmentResponse>();
        }
        
        return null;
    }

    public bool IsAuthenticated => !string.IsNullOrEmpty(_authToken);

    public void Logout()
    {
        _authToken = null;
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
}
