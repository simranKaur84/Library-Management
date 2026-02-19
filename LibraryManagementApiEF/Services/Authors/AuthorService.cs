using AutoMapper;
using Microsoft.EntityFrameworkCore;
using LibraryManagementApiEF.Services.Authors;
using LibraryManagementApiEF.Dtos.Author;
public class AuthorService : IAuthorService
{
    private readonly IMapper _mapper;
    private readonly AppDbContext _db;
    private readonly ILogger<BookService> _logger;

    public AuthorService(IMapper mapper,
        AppDbContext db,
        ILogger<BookService> logger)
    {
        _mapper = mapper;
        _db = db;
        _logger = logger;
    }

    public async Task<AuthorDto?> CreateAsync(CreateAuthorDto createAuthorDto)
    {
        try
        {
            var entity = _mapper.Map<Author>(createAuthorDto);
            _db.Authors.Add(entity);
            var book = await _db.SaveChangesAsync();
            _logger.LogInformation("Author record created !!");
            return _mapper.Map<AuthorDto>(entity); 
        }
        catch(Exception ex)
        {
            _logger.LogInformation(ex.Message);
        }
        return null;
    }

    public async Task<AuthorDto?> UpdateAsync(UpdateAuthorDto updateAuthorDto)
    {
        try
        {
            var updateEntity = _mapper.Map<Author>(updateAuthorDto);
            var existingAuthor = await _db.Authors.FirstOrDefaultAsync(b => b.Id == updateEntity.Id);
            if (existingAuthor == null)
            {
                _logger.LogInformation("Author with Id {Id} not found", updateEntity.Id);
                return null;  
            }
            _mapper.Map(updateAuthorDto, existingAuthor);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Author updated!!");
            return _mapper.Map<AuthorDto>(existingAuthor); 
        }
        catch(Exception ex)
        {
            _logger.LogInformation(ex.Message);
        }
        return null;
    }

    public async Task<AuthorDto?> GetAsync(int id)
    {
        try
        {
            var entity = await _db.Authors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if( entity is null)
            {
                _logger.LogInformation("Author is not found with the Id={id}",id);
            }
            _logger.LogInformation("Author information is fetched with Id={id}", id);
            return _mapper.Map<AuthorDto>(entity);
        }
        catch(Exception ex)
        {
            _logger.LogInformation(ex.Message);
            _logger.LogError("Error fetching the author with id={id}", id);
        }
        return null;
    }

    public async Task<List<AuthorDto>?> GetAllAsync()
    {
        try
        {
            var authors = await _db.Authors.AsNoTracking().ToListAsync();
            _logger.LogInformation("Fetched all the authors with count={Count}", authors.Count);
            return _mapper.Map<List<AuthorDto>>(authors);
        }
        catch (Exception ex)
        {
            _logger.LogInformation(ex.Message);
            _logger.LogError("Error fetching the records of all the authors.");
        }
        return null;
    }
}