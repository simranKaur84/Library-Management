using LibraryManagementApiEF.Dtos.Author;
using LibraryManagementApiEF.Services.Authors;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApiEF.Controllers
{
    [ApiController]
    [Route("api/authors")]
    [Authorize]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorService _authorService;

        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AuthorDto>> Create(CreateAuthorDto createAuthorDto)
        {
            if (string.IsNullOrWhiteSpace(createAuthorDto.Name))
                return BadRequest(new { message = "Author name is required" });

            var result = await _authorService.CreateAsync(createAuthorDto);
            if (result == null)
                return BadRequest(new { message = "Could not create author" });

            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<ActionResult<AuthorDto?>> GetAsync(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id must be greater than zero" });

            var result = await _authorService.GetAsync(id);
            if (result == null)
                return NotFound(new { message = "Author not found" });

            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<ActionResult<List<AuthorDto>?>> GetAllAsync()
        {
            var allAuthors = await _authorService.GetAllAsync();
            return Ok(allAuthors ?? new List<AuthorDto>());
        }

        [HttpPut("update")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<AuthorDto?>> UpdateAsync(UpdateAuthorDto updateAuthorDto)
        {
            if (updateAuthorDto == null)
                return BadRequest(new { message = "The entity cannot be null" });

            var updatedAuthor = await _authorService.UpdateAsync(updateAuthorDto);
            if (updatedAuthor == null)
                return NotFound(new { message = "Author not found" });

            return Ok(updatedAuthor);
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id must be greater than zero" });

            var deleted = await _authorService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = "Author not found" });

            return Ok(new { message = "Author deleted successfully" });
        }
    }
}
