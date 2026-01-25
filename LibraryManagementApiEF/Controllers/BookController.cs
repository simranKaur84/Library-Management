using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    public readonly BookService _bookService;
    public BooksController(BookService bookService)
    {
        _bookService = bookService;
    }

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create(CreateBookDto createBookDto)
    {
        if(string.IsNullOrWhiteSpace(createBookDto.Title))
            return BadRequest(new {message = "Book Title is required"});
        var result = _bookService.CreateAsync(createBookDto);
        return Ok(result);
    }
}