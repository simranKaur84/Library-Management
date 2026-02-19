using System.Net.Http.Json;
using LibraryManagementApp.Helpers;
public class ApiHelper : IApiHelper
{
    private readonly HttpClient _http;
    private readonly ILogger<ApiHelper> _logger;

    public ApiHelper(HttpClient http, ILogger<ApiHelper> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string relativeUrl, CancellationToken ct = default)
    {
        try
        {
            return await _http.GetFromJsonAsync<T>(relativeUrl, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GET failed: {Url}", relativeUrl);
            return default;
        }
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(string relativeUrl, TRequest body, CancellationToken ct = default)
    {
        try
        {
            var res = await _http.PostAsJsonAsync(relativeUrl, body, ct);
            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("POST failed: {Url} Status={Status}", relativeUrl, (int)res.StatusCode);
                return default;
            }

            return await res.Content.ReadFromJsonAsync<TResponse>(cancellationToken: ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "POST failed: {Url}", relativeUrl);
            return default;
        }
    }

    public async Task<TResponse?> PutAsync<TRequest, TResponse>(string relativeUrl, TRequest body, CancellationToken ct = default)
    {
        try
        {
            var res = await _http.PutAsJsonAsync(relativeUrl, body, ct);
            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("PUT failed: {Url} Status={Status}", relativeUrl, (int)res.StatusCode);
                return default;
            }

            return await res.Content.ReadFromJsonAsync<TResponse>(cancellationToken: ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "PUT failed: {Url}", relativeUrl);
            return default;
        }
    }

    public async Task<bool> DeleteAsync(string relativeUrl, CancellationToken ct = default)
    {
        try
        {
            var res = await _http.DeleteAsync(relativeUrl, ct);
            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("DELETE failed: {Url} Status={Status}", relativeUrl, (int)res.StatusCode);
                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "DELETE failed: {Url}", relativeUrl);
            return false;
        }
    }
}
