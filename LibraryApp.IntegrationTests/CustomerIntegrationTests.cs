// LibraryApp.IntegrationTests/CustomerIntegrationTests.cs
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using LibraryManagementApiEF;
using Microsoft.Extensions.DependencyInjection;

public class CustomerIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public CustomerIntegrationTests(CustomWebApplicationFactory factory)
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

    private static CreateCustomerDto MakeCreateDto(
        string firstName = "John",
        string lastName = "Doe",
        string contact = "4161234567",
        string email = "john@example.com")
        => new CreateCustomerDto(firstName, lastName, contact, email);

    private static UpdateCustomerDto MakeUpdateDto(
        string contact = "4169876543",
        string email = "updated@example.com")
        => new UpdateCustomerDto(contact, email);

    private async Task<CustomerDto?> CreateCustomerAsync(CreateCustomerDto? dto = null)
    {
        SetAdminToken();
        dto ??= MakeCreateDto();
        var response = await _client.PostAsJsonAsync("api/customers/create", dto);
        return await response.Content.ReadFromJsonAsync<CustomerDto>();
    }

    // ── POST api/customers/create ─────────────────

    [Fact]
    public async Task CreateCustomer_ShouldReturn200_WhenAdminCreatesValidCustomer()
    {
        SetAdminToken();
        var dto = MakeCreateDto("Alice", "Smith", "4160000001", "alice@example.com");

        var response = await _client.PostAsJsonAsync("api/customers/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var customer = await response.Content.ReadFromJsonAsync<CustomerDto>();
        customer.Should().NotBeNull();
        customer!.FirstName.Should().Be("Alice");
        customer.LastName.Should().Be("Smith");
        customer.Email.Should().Be("alice@example.com");
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn401_WhenNoToken()
    {
        ClearToken();
        var dto = MakeCreateDto();

        var response = await _client.PostAsJsonAsync("api/customers/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn403_WhenCustomerTriesToCreate()
    {
        SetCustomerToken();
        var dto = MakeCreateDto();

        var response = await _client.PostAsJsonAsync("api/customers/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn400_WhenFirstNameIsEmpty()
    {
        SetAdminToken();
        var dto = new CreateCustomerDto("", "Doe", "4161234567", "test@example.com");

        var response = await _client.PostAsJsonAsync("api/customers/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn400_WhenLastNameIsEmpty()
    {
        SetAdminToken();
        var dto = new CreateCustomerDto("John", "", "4161234567", "test@example.com");

        var response = await _client.PostAsJsonAsync("api/customers/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn400_WhenEmailIsEmpty()
    {
        SetAdminToken();
        var dto = new CreateCustomerDto("John", "Doe", "4161234567", "");

        var response = await _client.PostAsJsonAsync("api/customers/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreateCustomer_ShouldReturn400_WhenContactIsEmpty()
    {
        SetAdminToken();
        var dto = new CreateCustomerDto("John", "Doe", "", "test@example.com");

        var response = await _client.PostAsJsonAsync("api/customers/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ── GET api/customers ─────────────────────────

    [Fact]
    public async Task GetAllCustomers_ShouldReturn200_WhenAdminRequests()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/customers");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var customers = await response.Content.ReadFromJsonAsync<List<CustomerDto>>();
        customers.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAllCustomers_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.GetAsync("api/customers");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAllCustomers_ShouldReturn403_WhenCustomerRequests()
    {
        SetCustomerToken();

        var response = await _client.GetAsync("api/customers");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task GetAllCustomers_ShouldReturnCreatedCustomer_AfterCreation()
    {
        SetAdminToken();
        await _client.PostAsJsonAsync("api/customers/create",
            MakeCreateDto("Bob", "Jones", "4160000002", "bob@example.com"));

        var response = await _client.GetAsync("api/customers");
        var customers = await response.Content.ReadFromJsonAsync<List<CustomerDto>>();

        customers.Should().NotBeNull();
        customers!.Any(c => c.Email == "bob@example.com").Should().BeTrue();
    }

    // ── GET api/customers/{id} ────────────────────

    [Fact]
    public async Task GetCustomer_ShouldReturn200_WhenCustomerExists()
    {
        var created = await CreateCustomerAsync(
            MakeCreateDto("Carol", "White", "4160000003", "carol@example.com"));

        SetAdminToken();
        var response = await _client.GetAsync($"api/customers/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var customer = await response.Content.ReadFromJsonAsync<CustomerDto>();
        customer.Should().NotBeNull();
        customer!.FirstName.Should().Be("Carol");
        customer.Email.Should().Be("carol@example.com");
    }

    [Fact]
    public async Task GetCustomer_ShouldReturn404_WhenCustomerDoesNotExist()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/customers/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetCustomer_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/customers/0");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetCustomer_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.GetAsync("api/customers/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetCustomer_ShouldReturn403_WhenCustomerRequests()
    {
        SetCustomerToken();

        var response = await _client.GetAsync("api/customers/1");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // ── PUT api/customers/update/{id} ─────────────

    [Fact]
    public async Task UpdateCustomer_ShouldReturn200_WhenAdminUpdatesExistingCustomer()
    {
        var created = await CreateCustomerAsync(
            MakeCreateDto("Dave", "Brown", "4160000004", "dave@example.com"));

        SetAdminToken();
        var updateDto = new UpdateCustomerDto("4169999999", "dave.updated@example.com");

        var response = await _client.PutAsJsonAsync($"api/customers/update/{created!.Id}", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<CustomerDto>();
        updated.Should().NotBeNull();
        updated!.ContactNumber.Should().Be("4169999999");
        updated.Email.Should().Be("dave.updated@example.com");
    }

    [Fact]
    public async Task UpdateCustomer_ShouldReturn404_WhenCustomerDoesNotExist()
    {
        SetAdminToken();
        var updateDto = new UpdateCustomerDto("4169999999", "ghost@example.com");

        var response = await _client.PutAsJsonAsync("api/customers/update/99999", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateCustomer_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();
        var updateDto = new UpdateCustomerDto("4169999999", "test@example.com");

        var response = await _client.PutAsJsonAsync("api/customers/update/0", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateCustomer_ShouldReturn403_WhenCustomerTriesToUpdate()
    {
        SetCustomerToken();
        var updateDto = new UpdateCustomerDto("4169999999", "hacked@example.com");

        var response = await _client.PutAsJsonAsync("api/customers/update/1", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task UpdateCustomer_ShouldReturn401_WhenNoToken()
    {
        ClearToken();
        var updateDto = new UpdateCustomerDto("4169999999", "test@example.com");

        var response = await _client.PutAsJsonAsync("api/customers/update/1", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ── DELETE api/customers/delete/{id} ──────────

    [Fact]
    public async Task DeleteCustomer_ShouldReturn200_WhenAdminDeletesExistingCustomer()
    {
        var created = await CreateCustomerAsync(
            MakeCreateDto("Eve", "Black", "4160000005", "eve@example.com"));

        SetAdminToken();
        var response = await _client.DeleteAsync($"api/customers/delete/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteCustomer_ShouldReturn404_WhenCustomerDoesNotExist()
    {
        SetAdminToken();

        var response = await _client.DeleteAsync("api/customers/delete/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteCustomer_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();

        var response = await _client.DeleteAsync("api/customers/delete/0");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteCustomer_ShouldReturn403_WhenCustomerTriesToDelete()
    {
        SetCustomerToken();

        var response = await _client.DeleteAsync("api/customers/delete/1");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task DeleteCustomer_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.DeleteAsync("api/customers/delete/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}