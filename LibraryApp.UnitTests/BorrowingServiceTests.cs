using Moq;
using FluentAssertions;
using Moq.Protected;  // ← this is the missing one
using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using LibraryManagementApp.Services.Borrowing;
using LibraryManagementApp.Dtos.Borrowing;

public class BorrowingServiceTests
{
    private readonly Mock<IHttpContextAccessor> _mockHttpContextAccessor;
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly BorrowingService _service;

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public BorrowingServiceTests()
    {
        _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>(MockBehavior.Strict);

        _httpClient = new HttpClient(_mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("http://localhost/")
        };

        // Set up a fake session with a token by default
        var mockSession = new Mock<ISession>();
        byte[] tokenBytes = Encoding.UTF8.GetBytes("fake-jwt-token");
        mockSession
            .Setup(s => s.TryGetValue("AccessToken", out tokenBytes!))
            .Returns(true);

        var mockHttpContext = new Mock<HttpContext>();
        mockHttpContext.Setup(c => c.Session).Returns(mockSession.Object);

        _mockHttpContextAccessor
            .Setup(a => a.HttpContext)
            .Returns(mockHttpContext.Object);

        _service = new BorrowingService(_httpClient, _mockHttpContextAccessor.Object);
    }

    // ── Helpers ──────────────────────────────────

    private void SetupHttpResponse(HttpStatusCode statusCode, object? body = null)
    {
        var json = body is not null ? JsonSerializer.Serialize(body) : "";
        var response = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(response);
    }

    private static LendBookRequestDto MakeLendDto(int userId = 1, int bookId = 1)
        => new LendBookRequestDto { AppUserId = userId, BookId = bookId };

    private static List<BorrowedBookDto> MakeBorrowedBooks() => new()
    {
        new BorrowedBookDto
        {
            BorrowingId = 1,
            BookId = 1,
            Title = "Clean Code",
            ISBN = "123456",
            Genre = "Programming",
            BorrowedOnUtc = DateTime.UtcNow,
            IsReturned = false
        },
        new BorrowedBookDto
        {
            BorrowingId = 2,
            BookId = 2,
            Title = "The Pragmatic Programmer",
            ISBN = "654321",
            Genre = "Programming",
            BorrowedOnUtc = DateTime.UtcNow,
            IsReturned = true
        }
    };

    // ── LendBookAsync ────────────────────────────

    [Fact]
    public async Task LendBookAsync_ShouldReturnTrue_WhenApiSucceeds()
    {
        SetupHttpResponse(HttpStatusCode.OK);

        var result = await _service.LendBookAsync(MakeLendDto());

        result.Should().BeTrue();
    }

    [Fact]
    public async Task LendBookAsync_ShouldReturnFalse_WhenApiFails()
    {
        SetupHttpResponse(HttpStatusCode.BadRequest);

        var result = await _service.LendBookAsync(MakeLendDto());

        result.Should().BeFalse();
    }

    [Fact]
    public async Task LendBookAsync_ShouldReturnFalse_WhenDtoIsNull()
    {
        var result = await _service.LendBookAsync(null!);

        result.Should().BeFalse();
    }

    [Fact]
    public async Task LendBookAsync_ShouldReturnFalse_WhenServerError()
    {
        SetupHttpResponse(HttpStatusCode.InternalServerError);

        var result = await _service.LendBookAsync(MakeLendDto());

        result.Should().BeFalse();
    }

    // ── GetBorrowedBooksForUserAsync ─────────────

    [Fact]
    public async Task GetBorrowedBooksForUserAsync_ShouldReturnBooks_WhenApiSucceeds()
    {
        var books = MakeBorrowedBooks();
        SetupHttpResponse(HttpStatusCode.OK, books);

        var result = await _service.GetBorrowedBooksForUserAsync(1);

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].Title.Should().Be("Clean Code");
        result[1].Title.Should().Be("The Pragmatic Programmer");
    }

    [Fact]
    public async Task GetBorrowedBooksForUserAsync_ShouldReturnEmptyList_WhenApiFails()
    {
        SetupHttpResponse(HttpStatusCode.NotFound);

        var result = await _service.GetBorrowedBooksForUserAsync(1);

        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetBorrowedBooksForUserAsync_ShouldReturnEmptyList_WhenUserIdIsInvalid()
    {
        var result = await _service.GetBorrowedBooksForUserAsync(0);

        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetBorrowedBooksForUserAsync_ShouldReturnEmptyList_WhenUserIdIsNegative()
    {
        var result = await _service.GetBorrowedBooksForUserAsync(-1);

        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetBorrowedBooksForUserAsync_ShouldReturnOnlyUnreturnedBooks_WhenFiltered()
    {
        var books = MakeBorrowedBooks();
        SetupHttpResponse(HttpStatusCode.OK, books);

        var result = await _service.GetBorrowedBooksForUserAsync(1);

        var activeLoans = result.Where(b => !b.IsReturned).ToList();
        activeLoans.Should().HaveCount(1);
        activeLoans[0].Title.Should().Be("Clean Code");
    }
}