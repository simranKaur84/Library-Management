// LibraryApp.IntegrationTests/BorrowingIntegrationTests.cs
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using LibraryManagementApiEF;
using LibraryManagementApiEF.Dtos.Borrowing;
using LibraryManagementApiEF.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

public class BorrowingIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public BorrowingIntegrationTests(CustomWebApplicationFactory factory)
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

    // Seeds a real AppUser and returns their Id
    private async Task<int> SeedUserAsync(string email = "testuser@library.com")
    {
        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();

        var existing = await userManager.FindByEmailAsync(email);
        if (existing != null)
            return existing.Id;

        var user = new AppUser
        {
            Name = "Test User",
            UserName = email,
            Email = email,
            IsActive = true
        };

        await userManager.CreateAsync(user, "Test@123");
        await userManager.AddToRoleAsync(user, "Customer");

        var created = await userManager.FindByEmailAsync(email);
        return created!.Id;
    }

    // Seeds a real Book and returns its Id
    private async Task<int> SeedBookAsync(string title = "Test Book", int copies = 5)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var existing = db.Books.FirstOrDefault(b => b.Title == title);
        if (existing != null)
            return existing.Id;

        var book = new Book
        {
            Title = title,
            ISBN = Guid.NewGuid().ToString()[..10],
            Genre = "Test",
            Price = 10.00,
            NumberOfCopies = copies,
            AuthorId = 1,
            AuthorName = "Test Author"
        };

        db.Books.Add(book);
        await db.SaveChangesAsync();
        return book.Id;
    }

    // ── POST api/borrowing/lend ───────────────────

    [Fact]
    public async Task LendBook_ShouldReturn200_WhenAdminLendsValidBook()
    {
        var userId = await SeedUserAsync("lend1@library.com");
        var bookId = await SeedBookAsync("Lend Test Book 1");

        SetAdminToken();
        var dto = new LendBookRequestDto { AppUserId = userId, BookId = bookId };

        var response = await _client.PostAsJsonAsync("api/borrowing/lend", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task LendBook_ShouldReturn401_WhenNoToken()
    {
        ClearToken();
        var dto = new LendBookRequestDto { AppUserId = 1, BookId = 1 };

        var response = await _client.PostAsJsonAsync("api/borrowing/lend", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task LendBook_ShouldReturn403_WhenCustomerTriesToLend()
    {
        SetCustomerToken();
        var dto = new LendBookRequestDto { AppUserId = 1, BookId = 1 };

        var response = await _client.PostAsJsonAsync("api/borrowing/lend", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task LendBook_ShouldReturn400_WhenAppUserIdIsZero()
    {
        SetAdminToken();
        var dto = new LendBookRequestDto { AppUserId = 0, BookId = 1 };

        var response = await _client.PostAsJsonAsync("api/borrowing/lend", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task LendBook_ShouldReturn400_WhenBookIdIsZero()
    {
        SetAdminToken();
        var dto = new LendBookRequestDto { AppUserId = 1, BookId = 0 };

        var response = await _client.PostAsJsonAsync("api/borrowing/lend", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task LendBook_ShouldReturn404_WhenUserDoesNotExist()
    {
        var bookId = await SeedBookAsync("Lend Test Book 2");

        SetAdminToken();
        var dto = new LendBookRequestDto { AppUserId = 99999, BookId = bookId };

        var response = await _client.PostAsJsonAsync("api/borrowing/lend", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task LendBook_ShouldReturn404_WhenBookDoesNotExist()
    {
        var userId = await SeedUserAsync("lend2@library.com");

        SetAdminToken();
        var dto = new LendBookRequestDto { AppUserId = userId, BookId = 99999 };

        var response = await _client.PostAsJsonAsync("api/borrowing/lend", dto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task LendBook_ShouldReturn400_WhenNoCopiesAvailable()
    {
        var userId = await SeedUserAsync("lend3@library.com");
        // Seed book with 0 copies
        var bookId = await SeedBookAsync("No Copies Book", copies: 0);

        SetAdminToken();
        var dto = new LendBookRequestDto { AppUserId = userId, BookId = bookId };

        var response = await _client.PostAsJsonAsync("api/borrowing/lend", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task LendBook_ShouldDecreaseCopies_AfterSuccessfulLend()
    {
        var userId = await SeedUserAsync("lend4@library.com");
        var bookId = await SeedBookAsync("Copy Count Book", copies: 3);

        SetAdminToken();
        var dto = new LendBookRequestDto { AppUserId = userId, BookId = bookId };

        await _client.PostAsJsonAsync("api/borrowing/lend", dto);

        // Verify copies decreased in DB
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var book = db.Books.First(b => b.Id == bookId);
        book.NumberOfCopies.Should().Be(2);
    }

    // ── GET api/borrowing/user/{appUserId} ────────

    [Fact]
    public async Task GetBorrowedBooksForUser_ShouldReturn200_WhenAdminRequests()
    {
        var userId = await SeedUserAsync("get1@library.com");

        SetAdminToken();
        var response = await _client.GetAsync($"api/borrowing/user/{userId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetBorrowedBooksForUser_ShouldReturn200_WhenCustomerRequests()
    {
        var userId = await SeedUserAsync("get2@library.com");

        SetCustomerToken();
        var response = await _client.GetAsync($"api/borrowing/user/{userId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetBorrowedBooksForUser_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.GetAsync("api/borrowing/user/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetBorrowedBooksForUser_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/borrowing/user/0");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetBorrowedBooksForUser_ShouldReturnBorrowedBook_AfterLending()
    {
        var userId = await SeedUserAsync("get3@library.com");
        var bookId = await SeedBookAsync("Borrowed Book Test", copies: 5);

        // Lend the book
        SetAdminToken();
        var dto = new LendBookRequestDto { AppUserId = userId, BookId = bookId };
        await _client.PostAsJsonAsync("api/borrowing/lend", dto);

        // Get borrowed books for that user
        var response = await _client.GetAsync($"api/borrowing/user/{userId}");
        var books = await response.Content.ReadFromJsonAsync<List<BorrowedBookDto>>();

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        books.Should().NotBeNull();
        books!.Any(b => b.BookId == bookId).Should().BeTrue();
        books!.Any(b => b.IsReturned == false).Should().BeTrue();
    }
}