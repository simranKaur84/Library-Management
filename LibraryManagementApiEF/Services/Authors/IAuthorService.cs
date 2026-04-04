using LibraryManagementApiEF.Dtos.Author;

namespace LibraryManagementApiEF.Services.Authors
{
    public interface IAuthorService
    {
        Task<AuthorDto?> CreateAsync(CreateAuthorDto createAuthorDto);
        Task<AuthorDto?> UpdateAsync(UpdateAuthorDto updateAuthorDto);
        Task<AuthorDto?> GetAsync(int id);
        Task<List<AuthorDto>?> GetAllAsync();
        Task<bool> DeleteAsync(int id);
    }
}