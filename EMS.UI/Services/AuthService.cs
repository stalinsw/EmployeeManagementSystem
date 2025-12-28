using EMS.UI.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace EMS.UI.Services;

public class AuthService
{

    private readonly HttpClient _httpClient;
    private readonly LocalStorageService _localStorage;

    public AuthService(HttpClient httpClient, LocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public async Task<bool> Login (string email, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("auth/login", new
            { 
                Email = email,
                Password = password 
            });

        if(!response.IsSuccessStatusCode)
            return false;

        var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponse>>();

        var token = result.Data.Token;

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return true;
    }

    public async Task Logout()
    {
        await _localStorage.RemoveToken();
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }
}
