using LibraryManagementApiEF.Dtos;
using LibraryManagementApiEF.Services.LibraryBranches;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApiEF.Controllers
{
    [ApiController]
    [Route("api/librarybranches")]
    [Authorize]
    public class LibraryBranchController : ControllerBase
    {
        private readonly ILibraryBranchService _libraryBranchService;

        public LibraryBranchController(ILibraryBranchService libraryBranchService)
        {
            _libraryBranchService = libraryBranchService;
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<LibraryBranchDto>> Create(CreateLibraryBranchDto createLibraryBranchDto)
        {
            if (createLibraryBranchDto == null)
                return BadRequest(new { message = "Library branch data is required" });

            var result = await _libraryBranchService.CreateAsync(createLibraryBranchDto);
            if (result == null)
                return BadRequest(new { message = "Could not create library branch" });

            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<ActionResult<LibraryBranchDto?>> GetAsync(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id must be greater than zero" });

            var result = await _libraryBranchService.GetAsync(id);
            if (result == null)
                return NotFound(new { message = "Library branch not found" });

            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<ActionResult<List<LibraryBranchDto>?>> GetAllAsync()
        {
            var allBranches = await _libraryBranchService.GetAllAsync();
            return Ok(allBranches ?? new List<LibraryBranchDto>());
        }

        [HttpPut("update/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<LibraryBranchDto?>> UpdateAsync(int id, UpdateLibraryBranchDto updateLibraryBranchDto)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id must be greater than zero" });

            if (updateLibraryBranchDto == null)
                return BadRequest(new { message = "The entity cannot be null" });

            var updatedBranch = await _libraryBranchService.UpdateAsync(id, updateLibraryBranchDto);
            if (updatedBranch == null)
                return NotFound(new { message = "Library branch not found" });

            return Ok(updatedBranch);
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id must be greater than zero" });

            var deleted = await _libraryBranchService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = "Library branch not found" });

            return Ok(new { message = "Library branch deleted successfully" });
        }
    }
}
