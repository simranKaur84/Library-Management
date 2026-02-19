using AutoMapper;
using Microsoft.EntityFrameworkCore;
using LibraryManagementApiEF.Services.Books;
using LibraryManagementApiEF.Dtos.Book;
public class BookService : IBookService
{
    private readonly IMapper _mapper;
    private readonly AppDbContext _db;
    private readonly ILogger<BookService> _logger;

    public BookService(IMapper mapper,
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
            _logger.LogInformation("Book record created !!");
            return _mapper.Map<BookDto>(entity); 
        }
        catch(Exception ex)
        {
            _logger.LogInformation(ex.Message);
        }
        return null;
    }

    public async Task<BookDto?> UpdateAsync(UpdateBookDto updateBookDto)
    {
        try
        {
            var updateEntity = _mapper.Map<Book>(updateBookDto);
            var existingBook = await _db.Books.FirstOrDefaultAsync(b => b.Id == updateEntity.Id);
            if (existingBook == null)
            {
                _logger.LogInformation("Book with Id {Id} not found", updateEntity.Id);
                return null;  
            }
            _mapper.Map(updateBookDto, existingBook);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Book updated!!");
            return _mapper.Map<BookDto>(existingBook); 
        }
        catch(Exception ex)
        {
            _logger.LogInformation(ex.Message);
        }
        return null;
    }

    public async Task<BookDto?> GetAsync(int id)
    {
        try
        {
            var entity = await _db.Books.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if( entity is null)
            {
                _logger.LogInformation("Book is not found with the Id={id}",id);
            }
            _logger.LogInformation("Book information is fetched with Id={id}", id);
            return _mapper.Map<BookDto>(entity);
        }
        catch(Exception ex)
        {
            _logger.LogInformation(ex.Message);
            _logger.LogError("Error fetching the book with id={id}", id);
        }
        return null;
    }

    public async Task<List<BookDto>?> GetAllAsync()
    {
        try
        {
            var books = await _db.Books.AsNoTracking().ToListAsync();
            _logger.LogInformation("Fetched all the books with count={Count}", books.Count);
            return _mapper.Map<List<BookDto>>(books);
        }
        catch (Exception ex)
        {
            _logger.LogInformation(ex.Message);
            _logger.LogError("Error fetching the records of all the books.");
        }
        return null;
    }

    
}