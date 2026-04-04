using LibraryManagementApp.Dtos.Author;
using AutoMapper;
using LibraryManagementApp.Helpers;

namespace LibraryManagementApp.Services.Author;

public class AuthorService : IAuthorService
{
    private readonly IApiHelper _api;
    private readonly ILogger<AuthorService> _logger;

    public AuthorService(IApiHelper api, ILogger<AuthorService> logger)
    {
        _api = api;
        _logger = logger;
    }

      public async Task<AuthorDto?> CreateAsync(CreateAuthorDto createAuthorDto, CancellationToken ct = default)
    {
        var created = await _api.PostAsync<CreateAuthorDto, AuthorDto>(ApiUrls.Authors.Create(), createAuthorDto, ct);
        if (created is null)
            _logger.LogWarning("Author create failed.");
        return created;
    }

    public async Task<List<AuthorDto>> GetAllAsync(CancellationToken ct = default)
    {
        var authors = await _api.GetAsync<List<AuthorDto>>(ApiUrls.Authors.Base, ct);
        return authors ?? new List<AuthorDto>();
    }

    public async Task<AuthorDto?> GetAsync(int id, CancellationToken ct = default)
    {
        return await _api.GetAsync<AuthorDto>(ApiUrls.Authors.ById(id), ct);
    }

    public async Task<AuthorDto?> UpdateAsync(int id, UpdateAuthorDto updateAuthorDto, CancellationToken ct = default)
    {
        var updated = await _api.PutAsync<UpdateAuthorDto, AuthorDto>(ApiUrls.Authors.Update(), updateAuthorDto, ct);
        if (updated is null)
            _logger.LogWarning("Author update failed. Id={Id}", id);
        return updated;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var isDeleted = await _api.DeleteAsync(ApiUrls.Authors.Delete(id), ct);
        if (isDeleted)
            _logger.LogWarning("Author delete failed. Id={Id}", id);
        return isDeleted;
    }
}
