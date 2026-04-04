using System.Net.Http.Headers;
using System.Text.Json;
using LibraryManagementApp.Dtos.Auth;
using Microsoft.AspNetCore.Http;

namespace LibraryManagementApp.Services.User
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public UserService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<List<UserListItemDto>> GetAllUsersAsync()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("AccessToken");

            if (!string.IsNullOrWhiteSpace(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await _httpClient.GetAsync("api/customers");
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Customers API failed: {(int)response.StatusCode} - {json}");
            }

            return JsonSerializer.Deserialize<List<UserListItemDto>>(json, _jsonOptions)
                   ?? new List<UserListItemDto>();
        }
    }
}