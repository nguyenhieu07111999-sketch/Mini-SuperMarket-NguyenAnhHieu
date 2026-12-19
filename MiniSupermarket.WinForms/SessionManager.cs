using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        public static string JwtToken { get; private set; } = string.Empty;
        public static string CurrentRole { get; private set; } = string.Empty;
        public static string CurrentUsername { get; private set; } = string.Empty;

        internal static void Start(string token, string role, string username)
        {
            JwtToken = token;
            CurrentRole = role;
            CurrentUsername = username;
            ApiClientService.Client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public static void End()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
            CurrentUsername = string.Empty;
            ApiClientService.Client.DefaultRequestHeaders.Authorization = null;
        }
    }

    public static class ApiClientService
    {
        private static readonly HttpClient _client = new()
        {
            BaseAddress = new Uri("https://localhost:7041/api/")
        };

        internal static HttpClient Client => _client;

        public static async Task<bool> LoginAsync(string username, string password)
        {
            using var response = await _client.PostAsJsonAsync("auth/login", new
            {
                Username = username,
                Password = password
            });

            if (!response.IsSuccessStatusCode)
            {
                SessionManager.End();
                return false;
            }

            await using var stream = await response.Content.ReadAsStreamAsync();
            using var document = await JsonDocument.ParseAsync(stream);
            var root = document.RootElement;
            var token = root.GetProperty("token").GetString();
            var role = root.GetProperty("role").GetString();
            if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(role))
            {
                throw new InvalidOperationException("API đăng nhập không trả về token hoặc vai trò hợp lệ.");
            }

            SessionManager.Start(token, role, username);
            return true;
        }
    }
}
