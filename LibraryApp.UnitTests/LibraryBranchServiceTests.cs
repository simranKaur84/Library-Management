using Moq;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using LibraryManagementApp.Helpers;
using LibraryManagementApp.Services.LibraryBranch;
using LibraryManagementApp.Dtos.LibraryBranch;

public class LibraryBranchServiceTests
{
    private readonly Mock<IApiHelper> _mockApiHelper;
    private readonly Mock<ILogger<LibraryBranchService>> _mockLogger;
    private readonly LibraryBranchService _service;

    public LibraryBranchServiceTests()
    {
        _mockApiHelper = new Mock<IApiHelper>();
        _mockLogger = new Mock<ILogger<LibraryBranchService>>();
        _service = new LibraryBranchService(_mockApiHelper.Object, _mockLogger.Object);
    }

    // ── Helpers ──────────────────────────────────

    private static LibraryBranchDto MakeBranchDto(int id = 1, string name = "Main Branch", bool isActive = true)
        => new LibraryBranchDto(id, name, "123 Main St", "Toronto", "4161234567", "9AM-9PM", isActive);

    private static CreateLibraryBranchDto MakeCreateDto(string name = "Main Branch")
        => new CreateLibraryBranchDto(name, "123 Main St", "Toronto", "4161234567", "9AM-9PM");

    private static UpdateLibraryBranchDto MakeUpdateDto(string contact = "4169876543", string hours = "8AM-10PM", bool isActive = true)
        => new UpdateLibraryBranchDto(contact, hours, isActive);

    // ── CreateAsync ──────────────────────────────

    [Fact]
    public async Task CreateAsync_ShouldReturnBranchDto_WhenApiSucceeds()
    {
        var createDto = MakeCreateDto();
        var expectedBranch = MakeBranchDto();

        _mockApiHelper
            .Setup(a => a.PostAsync<CreateLibraryBranchDto, LibraryBranchDto>(It.IsAny<string>(), createDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedBranch);

        var result = await _service.CreateAsync(createDto);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("Main Branch");
        result.City.Should().Be("Toronto");
        result.IsBranchActive.Should().BeTrue();
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnNull_WhenApiFails()
    {
        var createDto = MakeCreateDto("Ghost Branch");

        _mockApiHelper
            .Setup(a => a.PostAsync<CreateLibraryBranchDto, LibraryBranchDto>(It.IsAny<string>(), createDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((LibraryBranchDto?)null);

        var result = await _service.CreateAsync(createDto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldLogWarning_WhenApiReturnsNull()
    {
        var createDto = MakeCreateDto("Ghost Branch");

        _mockApiHelper
            .Setup(a => a.PostAsync<CreateLibraryBranchDto, LibraryBranchDto>(It.IsAny<string>(), createDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((LibraryBranchDto?)null);

        await _service.CreateAsync(createDto);

        _mockLogger.Verify(
            l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Library branch create failed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    // ── GetAllAsync ──────────────────────────────

    [Fact]
    public async Task GetAllAsync_ShouldReturnListOfBranches_WhenApiSucceeds()
    {
        var branches = new List<LibraryBranchDto>
        {
            MakeBranchDto(1, "Main Branch"),
            MakeBranchDto(2, "North Branch"),
            MakeBranchDto(3, "South Branch")
        };

        _mockApiHelper
            .Setup(a => a.GetAsync<List<LibraryBranchDto>>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(branches);

        var result = await _service.GetAllAsync();

        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result[0].Name.Should().Be("Main Branch");
        result[1].Name.Should().Be("North Branch");
        result[2].Name.Should().Be("South Branch");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyList_WhenApiReturnsNull()
    {
        _mockApiHelper
            .Setup(a => a.GetAsync<List<LibraryBranchDto>>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<LibraryBranchDto>?)null);

        var result = await _service.GetAllAsync();

        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    // ── GetAsync ─────────────────────────────────

    [Fact]
    public async Task GetAsync_ShouldReturnBranch_WhenIdExists()
    {
        var branch = MakeBranchDto(1, "Main Branch");

        _mockApiHelper
            .Setup(a => a.GetAsync<LibraryBranchDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(branch);

        var result = await _service.GetAsync(1);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.Name.Should().Be("Main Branch");
        result.ContactNumber.Should().Be("4161234567");
    }

    [Fact]
    public async Task GetAsync_ShouldReturnNull_WhenIdDoesNotExist()
    {
        _mockApiHelper
            .Setup(a => a.GetAsync<LibraryBranchDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((LibraryBranchDto?)null);

        var result = await _service.GetAsync(99);

        result.Should().BeNull();
    }

    // ── UpdateAsync ──────────────────────────────

    [Fact]
    public async Task UpdateAsync_ShouldReturnUpdatedBranch_WhenApiSucceeds()
    {
        var updateDto = MakeUpdateDto("4169876543", "8AM-10PM", true);
        var updatedBranch = new LibraryBranchDto(1, "Main Branch", "123 Main St", "Toronto", "4169876543", "8AM-10PM", true);

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateLibraryBranchDto, LibraryBranchDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedBranch);

        var result = await _service.UpdateAsync(1, updateDto);

        result.Should().NotBeNull();
        result!.ContactNumber.Should().Be("4169876543");
        result.WorkingHours.Should().Be("8AM-10PM");
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenApiReturnsNull()
    {
        var updateDto = MakeUpdateDto();

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateLibraryBranchDto, LibraryBranchDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((LibraryBranchDto?)null);

        var result = await _service.UpdateAsync(99, updateDto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_ShouldLogWarning_WhenApiReturnsNull()
    {
        var updateDto = MakeUpdateDto();

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateLibraryBranchDto, LibraryBranchDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((LibraryBranchDto?)null);

        await _service.UpdateAsync(99, updateDto);

        _mockLogger.Verify(
            l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Library branch update failed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ShouldDeactivateBranch_WhenIsActiveIsFalse()
    {
        var updateDto = MakeUpdateDto(isActive: false);
        var deactivatedBranch = MakeBranchDto(1, "Main Branch", isActive: false);

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateLibraryBranchDto, LibraryBranchDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(deactivatedBranch);

        var result = await _service.UpdateAsync(1, updateDto);

        result.Should().NotBeNull();
        result!.IsBranchActive.Should().BeFalse();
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

    [Fact]
    public async Task DeleteAsync_ShouldLogWarning_WhenApiFails()
    {
        _mockApiHelper
            .Setup(a => a.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        await _service.DeleteAsync(99);

        _mockLogger.Verify(
            l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Library branch delete failed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}