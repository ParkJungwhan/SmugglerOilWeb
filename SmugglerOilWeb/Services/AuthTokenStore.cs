using System.Text.Json;
using Microsoft.JSInterop;
using SmugglerOilWeb.Contracts;

namespace SmugglerOilWeb.Services
{
    public sealed class AuthTokenStore
    {
        private const string TokenKey = "auth_token";
        private const string UserKey = "auth_user";
        private readonly IJSRuntime _js;

        public event Action<AuthUserResponse?>? UserChanged;

        public AuthTokenStore(IJSRuntime js)
        {
            _js = js;
        }

        public async Task SaveAsync(AuthResponse auth)
        {
            await _js.InvokeVoidAsync("localStorage.setItem", TokenKey, auth.Token);
            var userJson = JsonSerializer.Serialize(auth.User);
            await _js.InvokeVoidAsync("localStorage.setItem", UserKey, userJson);
            UserChanged?.Invoke(auth.User);
        }

        public async Task<AuthUserResponse?> GetUserAsync()
        {
            var userJson = await _js.InvokeAsync<string?>("localStorage.getItem", UserKey);
            if (string.IsNullOrWhiteSpace(userJson))
            {
                return null;
            }

            return JsonSerializer.Deserialize<AuthUserResponse>(userJson);
        }

        public async Task<string?> GetTokenAsync()
        {
            return await _js.InvokeAsync<string?>("localStorage.getItem", TokenKey);
        }

        public async Task ApplyAuthorizationAsync(HttpClient httpClient)
        {
            var token = await GetTokenAsync();
            if (!string.IsNullOrWhiteSpace(token))
            {
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task ClearAsync()
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", TokenKey);
            await _js.InvokeVoidAsync("localStorage.removeItem", UserKey);
            UserChanged?.Invoke(null);
        }
    }
}
