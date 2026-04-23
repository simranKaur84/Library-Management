using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using LibraryManagementApp.Dtos.Borrowing;
using Microsoft.AspNetCore.Http;

namespace LibraryManagementApp.Services.Borrowing
{
    public class BorrowingService : IBorrowingService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public BorrowingService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
        }

        private void AddBearerToken()
        {
            var token = _httpContextAccessor.HttpContext?.Session.GetString("AccessToken");

            _httpClient.DefaultRequestHeaders.Authorization = null;

            if (!string.IsNullOrWhiteSpace(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        public async Task<bool> LendBookAsync(LendBookRequestDto dto)
        {
            if (dto == null)
                return false;

            AddBearerToken();

            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/borrowing/lend", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<BorrowedBookDto>> GetBorrowedBooksForUserAsync(int appUserId)
        {
            if (appUserId <= 0)
                return new List<BorrowedBookDto>();

            AddBearerToken();

            var response = await _httpClient.GetAsync($"api/borrowing/user/{appUserId}");

            if (!response.IsSuccessStatusCode)
                return new List<BorrowedBookDto>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<BorrowedBookDto>>(json, _jsonOptions)
                   ?? new List<BorrowedBookDto>();
        }

        public async Task<List<BorrowedBookDto>> GetMyBorrowedBooksAsync(int userId)
        {
            return await GetBorrowedBooksForUserAsync(userId);
        }
    }
}