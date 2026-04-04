using LibraryManagementApp.Dtos.Book;
namespace LibraryManagementApp.Services.Book;

public interface IBookService
{
    Task<BookDto?> CreateAsync(CreateBookDto createBookDto, CancellationToken ct = default);
    Task<List<BookDto>> GetAllAsync(CancellationToken ct = default);
    Task<BookDto?> GetAsync(int id, CancellationToken ct = default);
    Task<BookDto?> UpdateAsync(int id, UpdateBookDto updateBookDto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
