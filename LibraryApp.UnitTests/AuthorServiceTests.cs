using Moq;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using LibraryManagementApp.Helpers;
using LibraryManagementApp.Services.Author;
using LibraryManagementApp.Dtos.Author;

public class AuthorServiceTests
{
    private readonly Mock<IApiHelper> _mockApiHelper;
    private readonly Mock<ILogger<AuthorService>> _mockLogger;
    private readonly AuthorService _service;

    public AuthorServiceTests()
    {
        _mockApiHelper = new Mock<IApiHelper>();
        _mockLogger = new Mock<ILogger<AuthorService>>();
        _service = new AuthorService(_mockApiHelper.Object, _mockLogger.Object);
    }

    // ── Helpers ──────────────────────────────────

    private static AuthorDto MakeAuthorDto(int id = 1, string name = "Robert Martin")
        => new AuthorDto(id, name);

    private static CreateAuthorDto MakeCreateDto(string name = "Robert Martin", string nationality = "American")
        => new CreateAuthorDto(name, nationality);

    private static UpdateAuthorDto MakeUpdateDto(int id = 1, string name = "Updated Author", string nationality = "Canadian")
        => new UpdateAuthorDto(id, name, nationality);

    // ── CreateAsync ──────────────────────────────

    [Fact]
    public async Task CreateAsync_ShouldReturnAuthorDto_WhenApiSucceeds()
    {
        var createDto = MakeCreateDto();
        var expectedAuthor = MakeAuthorDto();

        _mockApiHelper
            .Setup(a => a.PostAsync<CreateAuthorDto, AuthorDto>(It.IsAny<string>(), createDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedAuthor);

        var result = await _service.CreateAsync(createDto);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("Robert Martin");
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnNull_WhenApiFails()
    {
        var createDto = MakeCreateDto("Ghost Author", "Unknown");

        _mockApiHelper
            .Setup(a => a.PostAsync<CreateAuthorDto, AuthorDto>(It.IsAny<string>(), createDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AuthorDto?)null);

        var result = await _service.CreateAsync(createDto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldLogWarning_WhenApiReturnsNull()
    {
        var createDto = MakeCreateDto("Ghost Author", "Unknown");

        _mockApiHelper
            .Setup(a => a.PostAsync<CreateAuthorDto, AuthorDto>(It.IsAny<string>(), createDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AuthorDto?)null);

        await _service.CreateAsync(createDto);

        _mockLogger.Verify(
            l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Author create failed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    // ── GetAllAsync ──────────────────────────────

    [Fact]
    public async Task GetAllAsync_ShouldReturnListOfAuthors_WhenApiSucceeds()
    {
        var authors = new List<AuthorDto>
        {
            MakeAuthorDto(1, "Robert Martin"),
            MakeAuthorDto(2, "Martin Fowler")
        };

        _mockApiHelper
            .Setup(a => a.GetAsync<List<AuthorDto>>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(authors);

        var result = await _service.GetAllAsync();

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].Name.Should().Be("Robert Martin");
        result[1].Name.Should().Be("Martin Fowler");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyList_WhenApiReturnsNull()
    {
        _mockApiHelper
            .Setup(a => a.GetAsync<List<AuthorDto>>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<AuthorDto>?)null);

        var result = await _service.GetAllAsync();

        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    // ── GetAsync ─────────────────────────────────

    [Fact]
    public async Task GetAsync_ShouldReturnAuthor_WhenIdExists()
    {
        var author = MakeAuthorDto(1, "Robert Martin");

        _mockApiHelper
            .Setup(a => a.GetAsync<AuthorDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(author);

        var result = await _service.GetAsync(1);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("Robert Martin");
    }

    [Fact]
    public async Task GetAsync_ShouldReturnNull_WhenIdDoesNotExist()
    {
        _mockApiHelper
            .Setup(a => a.GetAsync<AuthorDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AuthorDto?)null);

        var result = await _service.GetAsync(99);

        result.Should().BeNull();
    }

    // ── UpdateAsync ──────────────────────────────

    [Fact]
    public async Task UpdateAsync_ShouldReturnUpdatedAuthor_WhenApiSucceeds()
    {
        var updateDto = MakeUpdateDto(1, "Updated Author");
        var updatedAuthor = MakeAuthorDto(1, "Updated Author");

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateAuthorDto, AuthorDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedAuthor);

        var result = await _service.UpdateAsync(1, updateDto);

        result.Should().NotBeNull();
        result!.Name.Should().Be("Updated Author");
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenApiReturnsNull()
    {
        var updateDto = MakeUpdateDto(99, "Ghost Author");

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateAuthorDto, AuthorDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AuthorDto?)null);

        var result = await _service.UpdateAsync(99, updateDto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_ShouldLogWarning_WhenApiReturnsNull()
    {
        var updateDto = MakeUpdateDto(99, "Ghost Author");

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateAuthorDto, AuthorDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((AuthorDto?)null);

        await _service.UpdateAsync(99, updateDto);

        _mockLogger.Verify(
            l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Author update failed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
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