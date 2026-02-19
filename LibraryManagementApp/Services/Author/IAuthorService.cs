using LibraryManagementApp.Dtos.Author;
namespace LibraryManagementApp.Services.Author;

public interface IAuthorService
{
    Task<List<AuthorDto>> GetAllAsync(CancellationToken ct = default);
    Task<AuthorDto?> GetAsync(int id, CancellationToken ct = default);
    Task<AuthorDto?> CreateAsync(CreateAuthorDto dto, CancellationToken ct = default);
    Task<AuthorDto?> UpdateAsync(int id, UpdateAuthorDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
