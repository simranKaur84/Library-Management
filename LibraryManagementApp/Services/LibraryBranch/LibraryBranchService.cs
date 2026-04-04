using LibraryManagementApp.Dtos.LibraryBranch;
using LibraryManagementApp.Helpers;

namespace LibraryManagementApp.Services.LibraryBranch;

public class LibraryBranchService : ILibraryBranchService
{
    private readonly IApiHelper _api;
    private readonly ILogger<LibraryBranchService> _logger;

    public LibraryBranchService(IApiHelper api, ILogger<LibraryBranchService> logger)
    {
        _api = api;
        _logger = logger;
    }

    public async Task<LibraryBranchDto?> CreateAsync(CreateLibraryBranchDto createLibraryBranchDto, CancellationToken ct = default)
    {
        var created = await _api.PostAsync<CreateLibraryBranchDto, LibraryBranchDto>(
            ApiUrls.LibraryBranches.Create(),
            createLibraryBranchDto,
            ct);

        if (created is null)
            _logger.LogWarning("Library branch create failed.");

        return created;
    }

    public async Task<List<LibraryBranchDto>> GetAllAsync(CancellationToken ct = default)
    {
        var branches = await _api.GetAsync<List<LibraryBranchDto>>(ApiUrls.LibraryBranches.Base, ct);
        return branches ?? new List<LibraryBranchDto>();
    }

    public async Task<LibraryBranchDto?> GetAsync(int id, CancellationToken ct = default)
    {
        return await _api.GetAsync<LibraryBranchDto>(ApiUrls.LibraryBranches.ById(id), ct);
    }

    public async Task<LibraryBranchDto?> UpdateAsync(int id, UpdateLibraryBranchDto updateLibraryBranchDto, CancellationToken ct = default)
    {
        var updated = await _api.PutAsync<UpdateLibraryBranchDto, LibraryBranchDto>(
            ApiUrls.LibraryBranches.Update(id),
            updateLibraryBranchDto,
            ct);

        if (updated is null)
            _logger.LogWarning("Library branch update failed. Id={Id}", id);

        return updated;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var isDeleted = await _api.DeleteAsync(ApiUrls.LibraryBranches.Delete(id), ct);

        if (!isDeleted)
            _logger.LogWarning("Library branch delete failed. Id={Id}", id);

        return isDeleted;
    }
}