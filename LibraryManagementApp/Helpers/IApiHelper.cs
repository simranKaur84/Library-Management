namespace LibraryManagementApp.Helpers;

public interface IApiHelper
{
    Task<T?> GetAsync<T>(string relativeUrl, CancellationToken ct = default);
    Task<TResponse?> PostAsync<TRequest, TResponse>(string relativeUrl, TRequest body, CancellationToken ct = default);
    Task<TResponse?> PutAsync<TRequest, TResponse>(string relativeUrl, TRequest body, CancellationToken ct = default);
    Task<bool> DeleteAsync(string relativeUrl, CancellationToken ct = default);
}
