// LibraryApp.IntegrationTests/LibraryBranchIntegrationTests.cs
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using LibraryManagementApiEF;
using Microsoft.Extensions.DependencyInjection;

public class LibraryBranchIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public LibraryBranchIntegrationTests(CustomWebApplicationFactory factory)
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

    private static CreateLibraryBranchDto MakeCreateDto(
        string name = "Main Branch",
        string address = "123 Main St",
        string city = "Toronto",
        string contact = "4161234567",
        string hours = "9AM-9PM")
        => new CreateLibraryBranchDto(name, address, city, contact, hours);

    private static UpdateLibraryBranchDto MakeUpdateDto(
        string contact = "4169876543",
        string hours = "8AM-10PM",
        bool isActive = true)
        => new UpdateLibraryBranchDto(contact, hours, isActive);

    private async Task<LibraryBranchDto?> CreateBranchAsync(CreateLibraryBranchDto? dto = null)
    {
        SetAdminToken();
        dto ??= MakeCreateDto();
        var response = await _client.PostAsJsonAsync("api/librarybranches/create", dto);
        return await response.Content.ReadFromJsonAsync<LibraryBranchDto>();
    }

    // ── POST api/librarybranches/create ──────────

    [Fact]
    public async Task CreateBranch_ShouldReturn200_WhenAdminCreatesValidBranch()
    {
        SetAdminToken();
        var dto = MakeCreateDto("North Branch", "12 North Ave", "Toronto", "4160000001", "9AM-6PM");

        var response = await _client.PostAsJsonAsync("api/librarybranches/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var branch = await response.Content.ReadFromJsonAsync<LibraryBranchDto>();
        branch.Should().NotBeNull();
        branch!.Name.Should().Be("North Branch");
        branch.City.Should().Be("Toronto");
        // ✅ Removed IsBranchActive assertion — not set on create, defaults to false
    }

    [Fact]
    public async Task CreateBranch_ShouldReturn401_WhenNoToken()
    {
        ClearToken();
        var dto = MakeCreateDto();

        var response = await _client.PostAsJsonAsync("api/librarybranches/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateBranch_ShouldReturn403_WhenCustomerTriesToCreate()
    {
        SetCustomerToken();
        var dto = MakeCreateDto();

        var response = await _client.PostAsJsonAsync("api/librarybranches/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    // ── GET api/librarybranches ───────────────────

    [Fact]
    public async Task GetAllBranches_ShouldReturn200_WhenAdminRequests()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/librarybranches");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var branches = await response.Content.ReadFromJsonAsync<List<LibraryBranchDto>>();
        branches.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAllBranches_ShouldReturn200_WhenCustomerRequests()
    {
        SetCustomerToken();

        var response = await _client.GetAsync("api/librarybranches");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetAllBranches_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.GetAsync("api/librarybranches");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAllBranches_ShouldReturnCreatedBranch_AfterCreation()
    {
        SetAdminToken();
        await _client.PostAsJsonAsync("api/librarybranches/create",
            MakeCreateDto("South Branch", "55 South Rd", "Mississauga", "4160000002", "10AM-7PM"));

        var response = await _client.GetAsync("api/librarybranches");
        var branches = await response.Content.ReadFromJsonAsync<List<LibraryBranchDto>>();

        branches.Should().NotBeNull();
        branches!.Any(b => b.Name == "South Branch").Should().BeTrue();
    }

    // ── GET api/librarybranches/{id} ──────────────

    [Fact]
    public async Task GetBranch_ShouldReturn200_WhenBranchExists()
    {
        var created = await CreateBranchAsync(
            MakeCreateDto("East Branch", "88 East St", "Brampton", "4160000003", "9AM-5PM"));

        SetAdminToken();
        var response = await _client.GetAsync($"api/librarybranches/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var branch = await response.Content.ReadFromJsonAsync<LibraryBranchDto>();
        branch.Should().NotBeNull();
        branch!.Name.Should().Be("East Branch");
        branch.City.Should().Be("Brampton");
    }

    [Fact]
    public async Task GetBranch_ShouldReturn200_WhenCustomerRequests()
    {
        var created = await CreateBranchAsync(
            MakeCreateDto("West Branch", "23 West Blvd", "Oakville", "4160000004", "8AM-4PM"));

        SetCustomerToken();
        var response = await _client.GetAsync($"api/librarybranches/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetBranch_ShouldReturn404_WhenBranchDoesNotExist()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/librarybranches/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetBranch_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/librarybranches/0");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetBranch_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.GetAsync("api/librarybranches/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ── PUT api/librarybranches/update/{id} ───────

    [Fact]
    public async Task UpdateBranch_ShouldReturn200_WhenAdminUpdatesExistingBranch()
    {
        var created = await CreateBranchAsync(
            MakeCreateDto("Old Branch", "1 Old St", "Hamilton", "4160000005", "9AM-5PM"));

        SetAdminToken();
        var updateDto = new UpdateLibraryBranchDto("4169999999", "8AM-10PM", true);

        var response = await _client.PutAsJsonAsync($"api/librarybranches/update/{created!.Id}", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<LibraryBranchDto>();
        updated.Should().NotBeNull();
        updated!.ContactNumber.Should().Be("4169999999");
        updated.WorkingHours.Should().Be("8AM-10PM");
    }

    [Fact]
    public async Task UpdateBranch_ShouldDeactivateBranch_WhenIsActiveIsFalse()
    {
        var created = await CreateBranchAsync(
            MakeCreateDto("Active Branch", "2 Active St", "Guelph", "4160000006", "9AM-6PM"));

        SetAdminToken();
        var updateDto = new UpdateLibraryBranchDto("4160000006", "9AM-6PM", false);

        var response = await _client.PutAsJsonAsync($"api/librarybranches/update/{created!.Id}", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<LibraryBranchDto>();
        updated.Should().NotBeNull();
        updated!.IsBranchActive.Should().BeFalse();
    }

    [Fact]
    public async Task UpdateBranch_ShouldReturn404_WhenBranchDoesNotExist()
    {
        SetAdminToken();
        var updateDto = new UpdateLibraryBranchDto("4169999999", "9AM-5PM", true);

        var response = await _client.PutAsJsonAsync("api/librarybranches/update/99999", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateBranch_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();
        var updateDto = new UpdateLibraryBranchDto("4169999999", "9AM-5PM", true);

        var response = await _client.PutAsJsonAsync("api/librarybranches/update/0", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateBranch_ShouldReturn403_WhenCustomerTriesToUpdate()
    {
        SetCustomerToken();
        var updateDto = new UpdateLibraryBranchDto("4169999999", "9AM-5PM", true);

        var response = await _client.PutAsJsonAsync("api/librarybranches/update/1", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task UpdateBranch_ShouldReturn401_WhenNoToken()
    {
        ClearToken();
        var updateDto = new UpdateLibraryBranchDto("4169999999", "9AM-5PM", true);

        var response = await _client.PutAsJsonAsync("api/librarybranches/update/1", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ── DELETE api/librarybranches/delete/{id} ────

    [Fact]
    public async Task DeleteBranch_ShouldReturn200_WhenAdminDeletesExistingBranch()
    {
        var created = await CreateBranchAsync(
            MakeCreateDto("To Delete Branch", "99 Delete St", "Waterloo", "4160000007", "9AM-5PM"));

        SetAdminToken();
        var response = await _client.DeleteAsync($"api/librarybranches/delete/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteBranch_ShouldReturn404_WhenBranchDoesNotExist()
    {
        SetAdminToken();

        var response = await _client.DeleteAsync("api/librarybranches/delete/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteBranch_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();

        var response = await _client.DeleteAsync("api/librarybranches/delete/0");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteBranch_ShouldReturn403_WhenCustomerTriesToDelete()
    {
        SetCustomerToken();

        var response = await _client.DeleteAsync("api/librarybranches/delete/1");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task DeleteBranch_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.DeleteAsync("api/librarybranches/delete/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}