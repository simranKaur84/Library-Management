using Moq;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using LibraryManagementApp.Helpers;
using LibraryManagementApp.Services.Book;
using LibraryManagementApp.Dtos.Book;
using LibraryManagementApp.Dtos.Author;

public class BookServiceTests
{
    private readonly Mock<IApiHelper> _mockApiHelper;
    private readonly Mock<ILogger<BookService>> _mockLogger;
    private readonly BookService _service;

    public BookServiceTests()
    {
        _mockApiHelper = new Mock<IApiHelper>();
        _mockLogger = new Mock<ILogger<BookService>>();
        _service = new BookService(_mockApiHelper.Object, _mockLogger.Object);
    }

    // ── Helpers ──────────────────────────────────

    private static BookDto MakeBookDto(int id = 1, string title = "Clean Code", string isbn = "123456")
        => new BookDto(id, title, 1, "Robert Martin", isbn, "Programming", 29.99, 5, null, new List<AuthorDto>());

    private static CreateBookDto MakeCreateDto(string title = "Clean Code", string isbn = "123456")
        => new CreateBookDto(title, 1, isbn, "Programming", 29.99, 5, null);

    private static UpdateBookDto MakeUpdateDto(int id = 1, string title = "Updated Title", string isbn = "123456")
        => new UpdateBookDto(id, title, "Programming", isbn, 29.99, 5, null);

    // ── CreateAsync ──────────────────────────────

    [Fact]
    public async Task CreateAsync_ShouldReturnBookDto_WhenApiSucceeds()
    {
        var createDto = MakeCreateDto();
        var expectedBook = MakeBookDto();

        _mockApiHelper
            .Setup(a => a.PostAsync<CreateBookDto, BookDto>(It.IsAny<string>(), createDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedBook);

        var result = await _service.CreateAsync(createDto);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Clean Code");
        result.ISBN.Should().Be("123456");
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnNull_WhenApiFails()
    {
        var createDto = MakeCreateDto("Ghost Book", "000000");

        _mockApiHelper
            .Setup(a => a.PostAsync<CreateBookDto, BookDto>(It.IsAny<string>(), createDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookDto?)null);

        var result = await _service.CreateAsync(createDto);

        result.Should().BeNull();
    }

    // ── GetAllAsync ──────────────────────────────

    [Fact]
    public async Task GetAllAsync_ShouldReturnListOfBooks_WhenApiSucceeds()
    {
        var books = new List<BookDto>
        {
            MakeBookDto(1, "Book One", "111111"),
            MakeBookDto(2, "Book Two", "222222")
        };

        _mockApiHelper
            .Setup(a => a.GetAsync<List<BookDto>>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(books);

        var result = await _service.GetAllAsync();

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].Title.Should().Be("Book One");
        result[1].Title.Should().Be("Book Two");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyList_WhenApiReturnsNull()
    {
        _mockApiHelper
            .Setup(a => a.GetAsync<List<BookDto>>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<BookDto>?)null);

        var result = await _service.GetAllAsync();

        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    // ── GetAsync ─────────────────────────────────

    [Fact]
    public async Task GetAsync_ShouldReturnBook_WhenIdExists()
    {
        var book = MakeBookDto(1, "Clean Code", "123456");

        _mockApiHelper
            .Setup(a => a.GetAsync<BookDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(book);

        var result = await _service.GetAsync(1);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Title.Should().Be("Clean Code");
    }

    [Fact]
    public async Task GetAsync_ShouldReturnNull_WhenIdDoesNotExist()
    {
        _mockApiHelper
            .Setup(a => a.GetAsync<BookDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookDto?)null);

        var result = await _service.GetAsync(99);

        result.Should().BeNull();
    }

    // ── UpdateAsync ──────────────────────────────

    [Fact]
    public async Task UpdateAsync_ShouldReturnUpdatedBook_WhenApiSucceeds()
    {
        var updateDto = MakeUpdateDto(1, "Updated Title");
        var updatedBook = MakeBookDto(1, "Updated Title", "123456");

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateBookDto, BookDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedBook);

        var result = await _service.UpdateAsync(1, updateDto);

        result.Should().NotBeNull();
        result!.Title.Should().Be("Updated Title");
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenApiReturnsNull()
    {
        var updateDto = MakeUpdateDto(99, "Ghost");

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateBookDto, BookDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((BookDto?)null);

        var result = await _service.UpdateAsync(99, updateDto);

        result.Should().BeNull();
    }

    // ── DeleteAsync ──────────────────────────────

    [Fact]
    public async Task DeleteAsync_ShouldReturnTrue_WhenApiSucceeds()
    {
        _mockApiHelper
            .Setup(a => a.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _service.DeleteAsync(1);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteAsync_ShouldReturnFalse_WhenApiFails()
    {
        _mockApiHelper
            .Setup(a => a.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var result = await _service.DeleteAsync(99);

        result.Should().BeFalse();
    }
}