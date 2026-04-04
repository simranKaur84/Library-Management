using Moq;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using LibraryManagementApp.Helpers;
using LibraryManagementApp.Services.Customer;
using LibraryManagementApp.Dtos.Customer;

public class CustomerServiceTests
{
    private readonly Mock<IApiHelper> _mockApiHelper;
    private readonly Mock<ILogger<CustomerService>> _mockLogger;
    private readonly CustomerService _service;

    public CustomerServiceTests()
    {
        _mockApiHelper = new Mock<IApiHelper>();
        _mockLogger = new Mock<ILogger<CustomerService>>();
        _service = new CustomerService(_mockApiHelper.Object, _mockLogger.Object);
    }

    // ── Helpers ──────────────────────────────────

    private static CustomerDto MakeCustomerDto(int id = 1, string firstName = "John", string lastName = "Doe")
        => new CustomerDto(id, firstName, lastName, "1234567890", "john@example.com", true);

    private static CreateCustomerDto MakeCreateDto(string firstName = "John", string lastName = "Doe")
        => new CreateCustomerDto(firstName, lastName, "1234567890", "john@example.com");

    private static UpdateCustomerDto MakeUpdateDto(string contact = "9876543210", string email = "updated@example.com")
        => new UpdateCustomerDto(contact, email);

    // ── CreateAsync ──────────────────────────────

    [Fact]
    public async Task CreateAsync_ShouldReturnCustomerDto_WhenApiSucceeds()
    {
        var createDto = MakeCreateDto();
        var expectedCustomer = MakeCustomerDto();

        _mockApiHelper
            .Setup(a => a.PostAsync<CreateCustomerDto, CustomerDto>(It.IsAny<string>(), createDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedCustomer);

        var result = await _service.CreateAsync(createDto);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.FirstName.Should().Be("John");
        result.LastName.Should().Be("Doe");
        result.Email.Should().Be("john@example.com");
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnNull_WhenApiFails()
    {
        var createDto = MakeCreateDto("Ghost", "User");

        _mockApiHelper
            .Setup(a => a.PostAsync<CreateCustomerDto, CustomerDto>(It.IsAny<string>(), createDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerDto?)null);

        var result = await _service.CreateAsync(createDto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldLogWarning_WhenApiReturnsNull()
    {
        var createDto = MakeCreateDto("Ghost", "User");

        _mockApiHelper
            .Setup(a => a.PostAsync<CreateCustomerDto, CustomerDto>(It.IsAny<string>(), createDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerDto?)null);

        await _service.CreateAsync(createDto);

        _mockLogger.Verify(
            l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Customer create failed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    // ── GetAllAsync ──────────────────────────────

    [Fact]
    public async Task GetAllAsync_ShouldReturnListOfCustomers_WhenApiSucceeds()
    {
        var customers = new List<CustomerDto>
        {
            MakeCustomerDto(1, "John", "Doe"),
            MakeCustomerDto(2, "Jane", "Smith")
        };

        _mockApiHelper
            .Setup(a => a.GetAsync<List<CustomerDto>>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(customers);

        var result = await _service.GetAllAsync();

        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result[0].FirstName.Should().Be("John");
        result[1].FirstName.Should().Be("Jane");
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnEmptyList_WhenApiReturnsNull()
    {
        _mockApiHelper
            .Setup(a => a.GetAsync<List<CustomerDto>>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<CustomerDto>?)null);

        var result = await _service.GetAllAsync();

        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    // ── GetAsync ─────────────────────────────────

    [Fact]
    public async Task GetAsync_ShouldReturnCustomer_WhenIdExists()
    {
        var customer = MakeCustomerDto(1, "John", "Doe");

        _mockApiHelper
            .Setup(a => a.GetAsync<CustomerDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var result = await _service.GetAsync(1);

        result.Should().NotBeNull();
        result!.Id.Should().Be(1);
        result.FirstName.Should().Be("John");
        result.Email.Should().Be("john@example.com");
    }

    [Fact]
    public async Task GetAsync_ShouldReturnNull_WhenIdDoesNotExist()
    {
        _mockApiHelper
            .Setup(a => a.GetAsync<CustomerDto>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerDto?)null);

        var result = await _service.GetAsync(99);

        result.Should().BeNull();
    }

    // ── UpdateAsync ──────────────────────────────

    [Fact]
    public async Task UpdateAsync_ShouldReturnUpdatedCustomer_WhenApiSucceeds()
    {
        var updateDto = MakeUpdateDto("9876543210", "updated@example.com");
        var updatedCustomer = new CustomerDto(1, "John", "Doe", "9876543210", "updated@example.com", true);

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateCustomerDto, CustomerDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updatedCustomer);

        var result = await _service.UpdateAsync(1, updateDto);

        result.Should().NotBeNull();
        result!.ContactNumber.Should().Be("9876543210");
        result.Email.Should().Be("updated@example.com");
    }

    [Fact]
    public async Task UpdateAsync_ShouldReturnNull_WhenApiReturnsNull()
    {
        var updateDto = MakeUpdateDto();

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateCustomerDto, CustomerDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerDto?)null);

        var result = await _service.UpdateAsync(99, updateDto);

        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_ShouldLogWarning_WhenApiReturnsNull()
    {
        var updateDto = MakeUpdateDto();

        _mockApiHelper
            .Setup(a => a.PutAsync<UpdateCustomerDto, CustomerDto>(It.IsAny<string>(), updateDto, It.IsAny<CancellationToken>()))
            .ReturnsAsync((CustomerDto?)null);

        await _service.UpdateAsync(99, updateDto);

        _mockLogger.Verify(
            l => l.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Customer update failed")),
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
                It.Is<It.IsAnyType>((v, _) => v.ToString()!.Contains("Customer delete failed")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }
}