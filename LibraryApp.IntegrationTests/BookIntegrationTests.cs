// LibraryApp.IntegrationTests/BookIntegrationTests.cs
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using LibraryManagementApiEF;
using LibraryManagementApiEF.Dtos.Book;
using LibraryManagementApiEF.Models;
using Microsoft.Extensions.DependencyInjection;

public class BookIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public BookIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    // ── Helpers ──────────────────────────────────

    private void SetAdminToken()
    {
        var token = JwtTokenHelper.GenerateAdminToken();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    private void SetCustomerToken()
    {
        var token = JwtTokenHelper.GenerateCustomerToken();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    private void ClearToken()
    {
        _client.DefaultRequestHeaders.Authorization = null;
    }

    private static CreateBookDto MakeCreateDto(
        string title = "Clean Code",
        string isbn = "123456",
        string genre = "Programming")
        => new CreateBookDto(title, 1, isbn, genre, 29.99, 5, null);

    private async Task<BookDto?> CreateBookAsync(CreateBookDto? dto = null)
    {
        SetAdminToken();
        dto ??= MakeCreateDto();
        var response = await _client.PostAsJsonAsync("api/books/create", dto);
        return await response.Content.ReadFromJsonAsync<BookDto>();
    }

    private async Task SeedBookAsync(Book book)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Books.Add(book);
        await db.SaveChangesAsync();
    }

    // ── POST api/books/create ─────────────────────

    [Fact]
    public async Task CreateBook_ShouldReturn200_WhenAdminCreatesValidBook()
    {
        SetAdminToken();
        var dto = MakeCreateDto("Clean Code", "ISBN-001");

        var response = await _client.PostAsJsonAsync("api/books/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var book = await response.Content.ReadFromJsonAsync<BookDto>();
        book.Should().NotBeNull();
        book!.Title.Should().Be("Clean Code");
        book.ISBN.Should().Be("ISBN-001");
    }

    [Fact]
    public async Task CreateBook_ShouldReturn401_WhenNoToken()
    {
        ClearToken();
        var dto = MakeCreateDto();

        var response = await _client.PostAsJsonAsync("api/books/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateBook_ShouldReturn403_WhenCustomerTriesToCreate()
    {
        SetCustomerToken();
        var dto = MakeCreateDto();

        var response = await _client.PostAsJsonAsync("api/books/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task CreateBook_ShouldReturn400_WhenTitleIsEmpty()
    {
        SetAdminToken();
        var dto = new CreateBookDto("", 1, "ISBN-002", "Fiction", 10.99, 3, null);

        var response = await _client.PostAsJsonAsync("api/books/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateBook_ShouldReturn400_WhenBodyIsNull()
    {
        SetAdminToken();

        var response = await _client.PostAsJsonAsync<CreateBookDto?>("api/books/create", null);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ── GET api/books ─────────────────────────────

    [Fact]
    public async Task GetAllBooks_ShouldReturn200_WhenAdminRequests()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/books");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>();
        books.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAllBooks_ShouldReturn200_WhenCustomerRequests()
    {
        SetCustomerToken();

        var response = await _client.GetAsync("api/books");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetAllBooks_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.GetAsync("api/books");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAllBooks_ShouldReturnCreatedBook_AfterCreation()
    {
        SetAdminToken();
        await _client.PostAsJsonAsync("api/books/create", MakeCreateDto("Design Patterns", "ISBN-003"));

        var response = await _client.GetAsync("api/books");
        var books = await response.Content.ReadFromJsonAsync<List<BookDto>>();

        books.Should().NotBeNull();
        books!.Any(b => b.Title == "Design Patterns").Should().BeTrue();
    }

    // ── GET api/books/{id} ────────────────────────

    [Fact]
    public async Task GetBook_ShouldReturn200_WhenBookExists()
    {
        var created = await CreateBookAsync(MakeCreateDto("Refactoring", "ISBN-004"));

        SetAdminToken();
        var response = await _client.GetAsync($"api/books/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var book = await response.Content.ReadFromJsonAsync<BookDto>();
        book.Should().NotBeNull();
        book!.Title.Should().Be("Refactoring");
    }

    [Fact]
    public async Task GetBook_ShouldReturn404_WhenBookDoesNotExist()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/books/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetBook_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/books/0");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetBook_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.GetAsync("api/books/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ── PUT api/books/update/{id} ─────────────────

    [Fact]
    public async Task UpdateBook_ShouldReturn200_WhenAdminUpdatesExistingBook()
    {
        var created = await CreateBookAsync(MakeCreateDto("Old Title", "ISBN-005"));

        SetAdminToken();
        // UpdateBookDto(int Id, string ISBN, double Price, int NumberOfCopies, string? Edition)
        var updateDto = new UpdateBookDto(created!.Id, "ISBN-005", 39.99, 10, "2nd");

        var response = await _client.PutAsJsonAsync($"api/books/update/{created.Id}", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<BookDto>();
        updated.Should().NotBeNull();
        updated!.ISBN.Should().Be("ISBN-005");
    }

    [Fact]
    public async Task UpdateBook_ShouldReturn404_WhenBookDoesNotExist()
    {
        SetAdminToken();
        var updateDto = new UpdateBookDto(99999, "ISBN-000", 9.99, 1, null);

        var response = await _client.PutAsJsonAsync("api/books/update/99999", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateBook_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();
        var updateDto = new UpdateBookDto(0, "ISBN-000", 9.99, 1, null);

        var response = await _client.PutAsJsonAsync("api/books/update/0", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateBook_ShouldReturn403_WhenCustomerTriesToUpdate()
    {
        SetCustomerToken();
        var updateDto = new UpdateBookDto(1, "ISBN-000", 9.99, 1, null);

        var response = await _client.PutAsJsonAsync("api/books/update/1", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // ── DELETE api/books/delete/{id} ──────────────

    [Fact]
    public async Task DeleteBook_ShouldReturn200_WhenAdminDeletesExistingBook()
    {
        var created = await CreateBookAsync(MakeCreateDto("To Delete", "ISBN-006"));

        SetAdminToken();
        var response = await _client.DeleteAsync($"api/books/delete/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteBook_ShouldReturn404_WhenBookDoesNotExist()
    {
        SetAdminToken();

        var response = await _client.DeleteAsync("api/books/delete/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteBook_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();

        var response = await _client.DeleteAsync("api/books/delete/0");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteBook_ShouldReturn403_WhenCustomerTriesToDelete()
    {
        SetCustomerToken();

        var response = await _client.DeleteAsync("api/books/delete/1");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task DeleteBook_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.DeleteAsync("api/books/delete/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}