using LibraryManagementApp.Helpers;
using LibraryManagementApp.Services.Book;
using LibraryManagementApp.Dtos.Book;
public class BookService : IBookService
{
    private readonly IApiHelper _apiHelper;
    private readonly ILogger<BookService> _logger;
    public BookService(IApiHelper apiHelper,
    ILogger<BookService> logger)
    {
        _apiHelper = apiHelper;
        _logger = logger;
    }

    public async Task<BookDto?> CreateAsync(CreateBookDto createBookDto, CancellationToken ct = default)
    {
        string createUrl = ApiUrls.Books.Create();
        var created = await _apiHelper.PostAsync<CreateBookDto, BookDto>(createUrl, createBookDto, ct);
        if (created is null)
            _logger.LogWarning("Book create failed.");
        return created;
    }
    public async Task<List<BookDto>> GetAllAsync(CancellationToken ct = default)
    {
        var books = await _apiHelper.GetAsync<List<BookDto>>(ApiUrls.Books.Base, ct);
        return books ?? new List<BookDto>();
    }
    public async Task<BookDto?> GetAsync(int id, CancellationToken ct = default)
    {
        return await _apiHelper.GetAsync<BookDto>(ApiUrls.Books.ById(id), ct);
    }
    public async Task<BookDto?> UpdateAsync(int id, UpdateBookDto updateBookDto, CancellationToken ct = default)
    {
        var updated = await _apiHelper.PutAsync<UpdateBookDto, BookDto>(ApiUrls.Books.Update(id), updateBookDto, ct);
        if (updated is null)
            _logger.LogWarning("Book update failed. Id={Id}", id);
        return updated;
    }
    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var isDeleted = await _apiHelper.DeleteAsync(ApiUrls.Books.Delete(id), ct);
        if (isDeleted)
            _logger.LogWarning("Book delete failed. Id={Id}", id);
        return isDeleted;
    }
}