using LibraryManagementApiEF.Dtos.Book;
using LibraryManagementApiEF.Services.Books;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApiEF.Controllers
{
    [ApiController]
    [Route("api/books")]
    [Authorize]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<BookDto>> Create([FromBody] CreateBookDto createBookDto)
        {
            if (createBookDto == null)
                return BadRequest(new { message = "Request body is required" });

            if (string.IsNullOrWhiteSpace(createBookDto.Title))
                return BadRequest(new { message = "Title is required" });

            var result = await _bookService.CreateAsync(createBookDto);
            if (result == null)
                return BadRequest(new { message = "Could not create book" });

            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<ActionResult<BookDto>> GetAsync(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id must be greater than zero" });

            var result = await _bookService.GetAsync(id);
            if (result == null)
                return NotFound(new { message = $"Book with id {id} was not found" });

            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Customer")]
        public async Task<ActionResult<List<BookDto>>> GetAllAsync()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books ?? new List<BookDto>());
        }

        [HttpPut("update/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<BookDto>> UpdateAsync(int id, [FromBody] UpdateBookDto updateBookDto)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id must be greater than zero" });

            if (updateBookDto == null)
                return BadRequest(new { message = "The entity cannot be null" });

            var updatedBook = await _bookService.UpdateAsync(id, updateBookDto);
            if (updatedBook == null)
                return NotFound(new { message = $"Book with id {id} was not found" });

            return Ok(updatedBook);
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id must be greater than zero" });

            var deleted = await _bookService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Book with id {id} was not found" });

            return Ok(new { message = "Book deleted successfully" });
        }
    }
}