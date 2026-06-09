using System;
using System.Threading.Tasks;

public class AuthApiService
{
    // Offline-only mock service. No backend calls.
    public AuthApiService()
    {
    }

    public Task<string?> Login(string email, string password)
    {
        // Mocked users (accept short developer test credentials too)
        if ((email == "demo" && password == "demo") ||
            (email == "test@test.com" && password == "password") ||
            (email == "sam" && password == "password123") ||
            (email == "test" && password == "test"))
        {
            return Task.FromResult<string?>("demo-token-" + Guid.NewGuid().ToString("n").Substring(0, 8));
        }

        return Task.FromResult<string?>(null);
    }

    public Task<bool> Register(RegisterRequestDto dto)
    {
        // Always succeed in demo mode
        return Task.FromResult(true);
    }
}