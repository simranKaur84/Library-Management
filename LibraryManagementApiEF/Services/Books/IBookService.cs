using LibraryManagementApiEF.Dtos.Book;

namespace LibraryManagementApiEF.Services.Books
{
    public interface IBookService
    {
        Task<BookDto?> CreateAsync(CreateBookDto createBookDto);
        Task<BookDto?> UpdateAsync(int id, UpdateBookDto updateBookDto);
        Task<BookDto?> GetAsync(int id);
        Task<List<BookDto>?> GetAllAsync();
        Task<bool> DeleteAsync(int id);
    }
}
