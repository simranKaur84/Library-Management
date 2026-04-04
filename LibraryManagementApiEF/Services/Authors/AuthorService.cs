using AutoMapper;
using Microsoft.EntityFrameworkCore;
using LibraryManagementApiEF.Dtos.Author;

namespace LibraryManagementApiEF.Services.Authors
{
    public class AuthorService : IAuthorService
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _db;
        private readonly ILogger<AuthorService> _logger;

        public AuthorService(
            IMapper mapper,
            AppDbContext db,
            ILogger<AuthorService> logger)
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
                await _db.SaveChangesAsync();

                _logger.LogInformation("Author record created.");
                return _mapper.Map<AuthorDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating author.");
                return null;
            }
        }

        public async Task<AuthorDto?> UpdateAsync(UpdateAuthorDto updateAuthorDto)
        {
            try
            {
                var existingAuthor = await _db.Authors.FirstOrDefaultAsync(a => a.Id == updateAuthorDto.Id);
                if (existingAuthor == null)
                {
                    _logger.LogInformation("Author with Id {Id} not found.", updateAuthorDto.Id);
                    return null;
                }

                _mapper.Map(updateAuthorDto, existingAuthor);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Author updated.");
                return _mapper.Map<AuthorDto>(existingAuthor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating author with Id {Id}.", updateAuthorDto.Id);
                return null;
            }
        }

        public async Task<AuthorDto?> GetAsync(int id)
        {
            try
            {
                var entity = await _db.Authors.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    _logger.LogInformation("Author with Id {Id} not found.", id);
                    return null;
                }

                return _mapper.Map<AuthorDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching author with Id {Id}.", id);
                return null;
            }
        }

        public async Task<List<AuthorDto>?> GetAllAsync()
        {
            try
            {
                var authors = await _db.Authors.AsNoTracking().ToListAsync();
                return _mapper.Map<List<AuthorDto>>(authors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all authors.");
                return null;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var existingAuthor = await _db.Authors.FirstOrDefaultAsync(a => a.Id == id);
                if (existingAuthor == null)
                {
                    _logger.LogInformation("Author with Id {Id} not found.", id);
                    return false;
                }

                _db.Authors.Remove(existingAuthor);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Author deleted. Id={Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting author with Id {Id}.", id);
                return false;
            }
        }
    }
}