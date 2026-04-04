using LibraryManagementApiEF.Dtos;

namespace LibraryManagementApiEF.Services.LibraryBranches
{
    public interface ILibraryBranchService
    {
        Task<LibraryBranchDto?> CreateAsync(CreateLibraryBranchDto createLibraryBranchDto);
        Task<LibraryBranchDto?> UpdateAsync(int id, UpdateLibraryBranchDto updateLibraryBranchDto);
        Task<LibraryBranchDto?> GetAsync(int id);
        Task<List<LibraryBranchDto>?> GetAllAsync();
        Task<bool> DeleteAsync(int id);
    }
}