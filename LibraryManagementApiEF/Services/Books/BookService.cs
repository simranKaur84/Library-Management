using AutoMapper;
using Microsoft.EntityFrameworkCore;
using LibraryManagementApiEF.Dtos.Book;
using LibraryManagementApiEF.Models;    
namespace LibraryManagementApiEF.Services.Books
{
    public class BookService : IBookService
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _db;
        private readonly ILogger<BookService> _logger;

        public BookService(
            IMapper mapper,
            AppDbContext db,
            ILogger<BookService> logger)
        {
            _mapper = mapper;
            _db = db;
            _logger = logger;
        }

        public async Task<BookDto?> CreateAsync(CreateBookDto createBookDto)
        {
            try
            {
                var entity = _mapper.Map<Book>(createBookDto);
                _db.Books.Add(entity);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Book record created.");
                return _mapper.Map<BookDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating book.");
                return null;
            }
        }

        public async Task<BookDto?> UpdateAsync(int id, UpdateBookDto updateBookDto)
        {
            try
            {
                var existingBook = await _db.Books.FirstOrDefaultAsync(b => b.Id == id);
                if (existingBook == null)
                {
                    _logger.LogInformation("Book with Id {Id} not found.", id);
                    return null;
                }

                _mapper.Map(updateBookDto, existingBook);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Book updated. Id={Id}", id);
                return _mapper.Map<BookDto>(existingBook);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating book with Id {Id}.", id);
                return null;
            }
        }

        public async Task<BookDto?> GetAsync(int id)
        {
            try
            {
                var entity = await _db.Books
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    _logger.LogInformation("Book with Id {Id} not found.", id);
                    return null;
                }

                return _mapper.Map<BookDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching book with Id {Id}.", id);
                return null;
            }
        }

        public async Task<List<BookDto>?> GetAllAsync()
        {
            try
            {
                var books = await _db.Books
                    .AsNoTracking()
                    .ToListAsync();

                return _mapper.Map<List<BookDto>>(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all books.");
                return null;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var existingBook = await _db.Books.FirstOrDefaultAsync(b => b.Id == id);
                if (existingBook == null)
                {
                    _logger.LogInformation("Book with Id {Id} not found.", id);
                    return false;
                }

                _db.Books.Remove(existingBook);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Book deleted. Id={Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting book with Id {Id}.", id);
                return false;
            }
        }
    }
}
