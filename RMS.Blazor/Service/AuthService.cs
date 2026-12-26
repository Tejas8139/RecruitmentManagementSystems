using System.Net.Http.Json;
using RMS.Blazor.Models;

namespace RMS.Blazor.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthSession _authSession;

        public AuthService(
            HttpClient httpClient,
            AuthSession authSession)
        {
            _httpClient = httpClient;
            _authSession = authSession;
        }

        public async Task<AuthResponse?> LoginAsync(LoginRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login",request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();

            if (authResponse != null)
            {
                _authSession.SetSession(authResponse.AccessToken, authResponse.Email, authResponse.Role, authResponse.ExpiresAt);
            }

            return authResponse;    
        }


        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();

            if (authResponse != null)
            {
                _authSession.SetSession(authResponse.AccessToken,authResponse.Email,authResponse.Role, authResponse.ExpiresAt);
            }

            return authResponse;
        }
        public void Logout()
        {
            _authSession.Logout();
        }
    }
}

