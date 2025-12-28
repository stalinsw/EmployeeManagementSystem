using System.Net.Http.Headers;

namespace EMS.UI.Services
{
    public class AuthStateInitializer
    {
        private readonly HttpClient _http;
        private readonly LocalStorageService _localStorage;

        public AuthStateInitializer(HttpClient http, LocalStorageService localStorage)
        {
            _http = http;
            _localStorage = localStorage;
        }

        public async Task InitializeAsync()
        {
            var token = await _localStorage.GetToken();

            if (!string.IsNullOrWhiteSpace(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }
    }
}
