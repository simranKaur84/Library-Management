using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace LibraryManagementApp.Helpers
{
    public class ApiHelper : IApiHelper
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ApiHelper> _logger;
        private readonly JsonSerializerOptions _jsonOptions;

        public ApiHelper(
            HttpClient httpClient,
            IHttpContextAccessor httpContextAccessor,
            ILogger<ApiHelper> logger)
        {
            _httpClient = httpClient;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;

            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        private string? GetAccessToken()
        {
            var token =
                _httpContextAccessor.HttpContext?.Session.GetString("AccessToken")
                ?? _httpContextAccessor.HttpContext?.User?.FindFirst("AccessToken")?.Value;

            if (string.IsNullOrWhiteSpace(token))
            {
                _logger.LogWarning("No access token found in session or claims.");
                return null;
            }

            var cleanToken = token.Trim().Trim('"');

            if (cleanToken.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                cleanToken = cleanToken.Substring("Bearer ".Length).Trim();
            }

            cleanToken = new string(cleanToken
                .Where(c => !char.IsWhiteSpace(c) && !char.IsControl(c))
                .ToArray());

            _logger.LogInformation("RAW TOKEN = [{Token}]", cleanToken);
            _logger.LogInformation("RAW TOKEN LENGTH = {Length}", cleanToken.Length);
            _logger.LogInformation("TOKEN PART COUNT = {Count}", cleanToken.Split('.').Length);

            return cleanToken;
        }

        public async Task<TResponse?> GetAsync<TResponse>(string url, CancellationToken ct = default)
        {
            try
            {
                var token = GetAccessToken();

                using var request = new HttpRequestMessage(HttpMethod.Get, url);

                if (!string.IsNullOrWhiteSpace(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    _logger.LogInformation("GET auth header set = {Header}", request.Headers.Authorization?.ToString());
                }

                _logger.LogInformation("GET {Url}", url);

                var response = await _httpClient.SendAsync(request, ct);
                var body = await response.Content.ReadAsStringAsync(ct);

                _logger.LogInformation("GET {Url} -> {StatusCode}, Body: {Body}",
                    url, response.StatusCode, body);

                if (!response.IsSuccessStatusCode)
                    return default;

                return JsonSerializer.Deserialize<TResponse>(body, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GET failed for {Url}", url);
                return default;
            }
        }

        public async Task<TResponse?> PostAsync<TRequest, TResponse>(
            string url,
            TRequest data,
            CancellationToken ct = default)
        {
            try
            {
                var token = GetAccessToken();
                var json = JsonSerializer.Serialize(data);

                using var request = new HttpRequestMessage(HttpMethod.Post, url);

                if (!string.IsNullOrWhiteSpace(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    _logger.LogInformation("POST auth header set = {Header}", request.Headers.Authorization?.ToString());
                }

                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                _logger.LogInformation("POST {Url} Payload: {Payload}", url, json);

                var response = await _httpClient.SendAsync(request, ct);
                var body = await response.Content.ReadAsStringAsync(ct);

                _logger.LogInformation("POST {Url} -> {StatusCode}, Body: {Body}",
                    url, response.StatusCode, body);

                if (!response.IsSuccessStatusCode)
                    return default;

                return JsonSerializer.Deserialize<TResponse>(body, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "POST failed for {Url}", url);
                return default;
            }
        }

        public async Task<TResponse?> PutAsync<TRequest, TResponse>(
            string url,
            TRequest data,
            CancellationToken ct = default)
        {
            try
            {
                var token = GetAccessToken();
                var json = JsonSerializer.Serialize(data);

                using var request = new HttpRequestMessage(HttpMethod.Put, url);

                if (!string.IsNullOrWhiteSpace(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    _logger.LogInformation("PUT auth header set = {Header}", request.Headers.Authorization?.ToString());
                }

                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                _logger.LogInformation("PUT {Url} Payload: {Payload}", url, json);

                var response = await _httpClient.SendAsync(request, ct);
                var body = await response.Content.ReadAsStringAsync(ct);

                _logger.LogInformation("PUT {Url} -> {StatusCode}, Body: {Body}",
                    url, response.StatusCode, body);

                if (!response.IsSuccessStatusCode)
                    return default;

                return JsonSerializer.Deserialize<TResponse>(body, _jsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "PUT failed for {Url}", url);
                return default;
            }
        }

        public async Task<bool> DeleteAsync(string url, CancellationToken ct = default)
        {
            try
            {
                var token = GetAccessToken();

                using var request = new HttpRequestMessage(HttpMethod.Delete, url);

                if (!string.IsNullOrWhiteSpace(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    _logger.LogInformation("DELETE auth header set = {Header}", request.Headers.Authorization?.ToString());
                }

                _logger.LogInformation("DELETE {Url}", url);

                var response = await _httpClient.SendAsync(request, ct);
                var body = await response.Content.ReadAsStringAsync(ct);

                _logger.LogInformation("DELETE {Url} -> {StatusCode}, Body: {Body}",
                    url, response.StatusCode, body);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DELETE failed for {Url}", url);
                return false;
            }
        }
    }
}
