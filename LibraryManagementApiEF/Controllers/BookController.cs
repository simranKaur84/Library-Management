using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementApiEF.Services.Books;
using LibraryManagementApiEF.Dtos.Book;
[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    public readonly IBookService _bookService;
    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpPost]
    [Route("create")]
    public async Task<ActionResult<BookDto>> Create(CreateBookDto createBookDto)
    {
        if(string.IsNullOrWhiteSpace(createBookDto.Title))
            return BadRequest(new {message = "Book Title is required"});
        var result = await _bookService.CreateAsync(createBookDto);
        return Ok(result);
    }

    [HttpGet]
    [Route("get/{id}")]
    public async Task<ActionResult<BookDto?>> GetAsync(int id)
    {
        if(id < 0)
            return BadRequest(new {message = "Id cannot be negative"});
        var result = await _bookService.GetAsync(id);
        return Ok(result);
    }

    [HttpGet]
    [Route("get")]
    public async Task<ActionResult<List<BookDto>?>> GetAllAsync()
    {
        var allBooks = await _bookService.GetAllAsync();
        if(allBooks == null)
            return BadRequest(new {message = "Could not fetch any record"});
        return Ok(allBooks);
    }

    [HttpPut]
    [Route("update")]
    public async Task<ActionResult<BookDto?>> UpdateAsync(UpdateBookDto updateBookDto)
    {
        if(updateBookDto == null)
            return BadRequest(new {message = "The entity cannot be null"});
        var updatedBook = await _bookService.UpdateAsync(updateBookDto);
        return Ok(updatedBook);
    }

        
}