using LibraryManagementApiEF.Dtos.Author;
using LibraryManagementApiEF.Services.Authors;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/authors")]
public class AuthorController : ControllerBase
{
    private readonly IAuthorService _authorService;
    public AuthorController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    [HttpPost]
    [Route("create")]
    public async Task<ActionResult<AuthorDto>> Create(CreateAuthorDto createAuthorDto)
    {
        if(string.IsNullOrWhiteSpace(createAuthorDto.Name))
            return BadRequest(new {message = "Author Name is required"});
        var result = await _authorService.CreateAsync(createAuthorDto);
        return Ok(result);
    }

    [HttpGet]
    [Route("get/{id}")]
    public async Task<ActionResult<AuthorDto?>> GetAsync(int id)
    {
        if(id < 0)
            return BadRequest(new {message = "Id cannot be negative"});
        var result = await _authorService.GetAsync(id);
        return Ok(result);
    }

    [HttpGet]
    [Route("get")]
    public async Task<ActionResult<List<AuthorDto>?>> GetAllAsync()
    {
        var allAuthors = await _authorService.GetAllAsync();
        if(allAuthors == null)
            return BadRequest(new {message = "Could not fetch any record"});
        return Ok(allAuthors);
    }

    [HttpPut]
    [Route("update")]
    public async Task<ActionResult<AuthorDto?>> UpdateAsync(UpdateAuthorDto updateAuthorDto)
    {
        if(updateAuthorDto == null)
            return BadRequest(new {message = "The entity cannot be null"});
        var updatedAuthor = await _authorService.UpdateAsync(updateAuthorDto);
        return Ok(updatedAuthor);
    }

}