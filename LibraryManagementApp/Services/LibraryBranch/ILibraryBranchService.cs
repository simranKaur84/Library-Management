using LibraryManagementApp.Dtos.LibraryBranch;

namespace LibraryManagementApp.Services.LibraryBranch;

public interface ILibraryBranchService
{
    Task<LibraryBranchDto?> CreateAsync(CreateLibraryBranchDto createLibraryBranchDto, CancellationToken ct = default);
    Task<List<LibraryBranchDto>> GetAllAsync(CancellationToken ct = default);
    Task<LibraryBranchDto?> GetAsync(int id, CancellationToken ct = default);
    Task<LibraryBranchDto?> UpdateAsync(int id, UpdateLibraryBranchDto updateLibraryBranchDto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}