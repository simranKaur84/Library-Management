using AutoMapper;
using Microsoft.EntityFrameworkCore;
using LibraryManagementApiEF.Dtos;

namespace LibraryManagementApiEF.Services.LibraryBranches
{
    public class LibraryBranchService : ILibraryBranchService
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _db;
        private readonly ILogger<LibraryBranchService> _logger;

        public LibraryBranchService(
            IMapper mapper,
            AppDbContext db,
            ILogger<LibraryBranchService> logger)
        {
            _mapper = mapper;
            _db = db;
            _logger = logger;
        }

        public async Task<LibraryBranchDto?> CreateAsync(CreateLibraryBranchDto createLibraryBranchDto)
        {
            try
            {
                var entity = _mapper.Map<LibraryBranch>(createLibraryBranchDto);
                _db.LibraryBranches.Add(entity);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Library branch record created.");
                return _mapper.Map<LibraryBranchDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating library branch.");
                return null;
            }
        }

        public async Task<LibraryBranchDto?> UpdateAsync(int id, UpdateLibraryBranchDto updateLibraryBranchDto)
        {
            try
            {
                var existingBranch = await _db.LibraryBranches.FirstOrDefaultAsync(b => b.Id == id);
                if (existingBranch == null)
                {
                    _logger.LogInformation("Library branch with Id {Id} not found.", id);
                    return null;
                }

                _mapper.Map(updateLibraryBranchDto, existingBranch);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Library branch updated. Id={Id}", id);
                return _mapper.Map<LibraryBranchDto>(existingBranch);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating library branch with Id {Id}.", id);
                return null;
            }
        }

        public async Task<LibraryBranchDto?> GetAsync(int id)
        {
            try
            {
                var entity = await _db.LibraryBranches.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    _logger.LogInformation("Library branch with Id {Id} not found.", id);
                    return null;
                }

                return _mapper.Map<LibraryBranchDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching library branch with Id {Id}.", id);
                return null;
            }
        }

        public async Task<List<LibraryBranchDto>?> GetAllAsync()
        {
            try
            {
                var branches = await _db.LibraryBranches.AsNoTracking().ToListAsync();
                return _mapper.Map<List<LibraryBranchDto>>(branches);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all library branches.");
                return null;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var existingBranch = await _db.LibraryBranches.FirstOrDefaultAsync(b => b.Id == id);
                if (existingBranch == null)
                {
                    _logger.LogInformation("Library branch with Id {Id} not found.", id);
                    return false;
                }

                _db.LibraryBranches.Remove(existingBranch);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Library branch deleted. Id={Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting library branch with Id {Id}.", id);
                return false;
            }
        }
    }
}