using LibraryManagementApiEF.Dtos.Book;
namespace LibraryManagementApiEF.Services.Books
{
    public interface IBookService
    {
        Task<BookDto?> CreateAsync(CreateBookDto createBookDto);

        Task<BookDto?> UpdateAsync(UpdateBookDto updateBookDto);

        Task<BookDto?> GetAsync(int id);

        Task<List<BookDto>?> GetAllAsync();
    }    
}

