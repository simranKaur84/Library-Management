using AutoMapper;

public class BookService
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

    
}