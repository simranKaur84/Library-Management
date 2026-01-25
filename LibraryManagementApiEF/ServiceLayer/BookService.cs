using AutoMapper;

public class BookService
{
    private readonly IMapper _mapper;
    private readonly AppDbContext _db;

    public BookService(IMapper mapper,
        AppDbContext db)
    {
        _mapper = mapper;
        _db = db;
    }

    public async Task<BookDto> CreateAsync(CreateBookDto createBookDto)
    {
        var entity = _mapper.Map<Book>(createBookDto);

        _db.Books.Add(entity);
        await _db.SaveChangesAsync();
        return _mapper.Map<BookDto>(entity);
    }
}