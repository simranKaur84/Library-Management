namespace LibraryManagementApp.Helpers
{
    public interface IApiHelper
    {
        Task<TResponse?> GetAsync<TResponse>(string url, CancellationToken ct = default);
        Task<TResponse?> PostAsync<TRequest, TResponse>(string url, TRequest data, CancellationToken ct = default);
        Task<TResponse?> PutAsync<TRequest, TResponse>(string url, TRequest data, CancellationToken ct = default);
        Task<bool> DeleteAsync(string url, CancellationToken ct = default);
    }
}