using System.Net.Http.Json;

public class AuthApiService
{
    private readonly HttpClient _http;

    public AuthApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<string?> Login(string email, string password)
    {
        var res = await _http.PostAsJsonAsync("api/auth/login", new
        {
            email,
            password
        });

        if (!res.IsSuccessStatusCode)
            return null;

        var data = await res.Content.ReadFromJsonAsync<AuthResponseDto>();
        return data?.Token;
    }

    public async Task<bool> Register(RegisterRequestDto dto)
    {
        var res = await _http.PostAsJsonAsync("api/auth/register", dto);
        return res.IsSuccessStatusCode;
    }
}