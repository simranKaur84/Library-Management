// LibraryApp.IntegrationTests/AuthorIntegrationTests.cs
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using FluentAssertions;
using LibraryManagementApiEF;
using LibraryManagementApiEF.Dtos.Author;
using Microsoft.Extensions.DependencyInjection;

public class AuthorIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public AuthorIntegrationTests(CustomWebApplicationFactory factory)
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

    private static CreateAuthorDto MakeCreateDto(
        string name = "Robert Martin",
        string nationality = "American")
        => new CreateAuthorDto(name, nationality);

    private static UpdateAuthorDto MakeUpdateDto(
        int id = 1,
        string name = "Updated Author",
        string nationality = "Canadian")
        => new UpdateAuthorDto(id, name, nationality);

    private async Task<AuthorDto?> CreateAuthorAsync(CreateAuthorDto? dto = null)
    {
        SetAdminToken();
        dto ??= MakeCreateDto();
        var response = await _client.PostAsJsonAsync("api/authors/create", dto);
        return await response.Content.ReadFromJsonAsync<AuthorDto>();
    }

    // ── POST api/authors/create ───────────────────

    [Fact]
    public async Task CreateAuthor_ShouldReturn200_WhenAdminCreatesValidAuthor()
    {
        SetAdminToken();
        var dto = MakeCreateDto("George Orwell", "British");

        var response = await _client.PostAsJsonAsync("api/authors/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var author = await response.Content.ReadFromJsonAsync<AuthorDto>();
        author.Should().NotBeNull();
        author!.Name.Should().Be("George Orwell");
    }

    [Fact]
    public async Task CreateAuthor_ShouldReturn401_WhenNoToken()
    {
        ClearToken();
        var dto = MakeCreateDto();

        var response = await _client.PostAsJsonAsync("api/authors/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateAuthor_ShouldReturn403_WhenCustomerTriesToCreate()
    {
        SetCustomerToken();
        var dto = MakeCreateDto();

        var response = await _client.PostAsJsonAsync("api/authors/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task CreateAuthor_ShouldReturn400_WhenNameIsEmpty()
    {
        SetAdminToken();
        var dto = new CreateAuthorDto("", "American");

        var response = await _client.PostAsJsonAsync("api/authors/create", dto);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    // ── GET api/authors ───────────────────────────

    [Fact]
    public async Task GetAllAuthors_ShouldReturn200_WhenAdminRequests()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/authors");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var authors = await response.Content.ReadFromJsonAsync<List<AuthorDto>>();
        authors.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAllAuthors_ShouldReturn200_WhenCustomerRequests()
    {
        SetCustomerToken();

        var response = await _client.GetAsync("api/authors");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetAllAuthors_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.GetAsync("api/authors");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetAllAuthors_ShouldReturnCreatedAuthor_AfterCreation()
    {
        SetAdminToken();
        await _client.PostAsJsonAsync("api/authors/create", MakeCreateDto("Jane Austen", "British"));

        var response = await _client.GetAsync("api/authors");
        var authors = await response.Content.ReadFromJsonAsync<List<AuthorDto>>();

        authors.Should().NotBeNull();
        authors!.Any(a => a.Name == "Jane Austen").Should().BeTrue();
    }

    // ── GET api/authors/{id} ──────────────────────

    [Fact]
    public async Task GetAuthor_ShouldReturn200_WhenAuthorExists()
    {
        var created = await CreateAuthorAsync(MakeCreateDto("Mark Twain", "American"));

        SetAdminToken();
        var response = await _client.GetAsync($"api/authors/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var author = await response.Content.ReadFromJsonAsync<AuthorDto>();
        author.Should().NotBeNull();
        author!.Name.Should().Be("Mark Twain");
    }

    [Fact]
    public async Task GetAuthor_ShouldReturn404_WhenAuthorDoesNotExist()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/authors/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetAuthor_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();

        var response = await _client.GetAsync("api/authors/0");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetAuthor_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.GetAsync("api/authors/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ── PUT api/authors/update ────────────────────

    [Fact]
    public async Task UpdateAuthor_ShouldReturn200_WhenAdminUpdatesExistingAuthor()
    {
        var created = await CreateAuthorAsync(MakeCreateDto("Old Name", "British"));

        SetAdminToken();
        var updateDto = new UpdateAuthorDto(created!.Id, "New Name", "American");

        var response = await _client.PutAsJsonAsync("api/authors/update", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = await response.Content.ReadFromJsonAsync<AuthorDto>();
        updated.Should().NotBeNull();
        updated!.Name.Should().Be("New Name");
    }

    [Fact]
    public async Task UpdateAuthor_ShouldReturn404_WhenAuthorDoesNotExist()
    {
        SetAdminToken();
        var updateDto = new UpdateAuthorDto(99999, "Ghost Author", "Unknown");

        var response = await _client.PutAsJsonAsync("api/authors/update", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateAuthor_ShouldReturn403_WhenCustomerTriesToUpdate()
    {
        SetCustomerToken();
        var updateDto = new UpdateAuthorDto(1, "Hacked", "Unknown");

        var response = await _client.PutAsJsonAsync("api/authors/update", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task UpdateAuthor_ShouldReturn401_WhenNoToken()
    {
        ClearToken();
        var updateDto = new UpdateAuthorDto(1, "Test", "American");

        var response = await _client.PutAsJsonAsync("api/authors/update", updateDto);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    // ── DELETE api/authors/delete/{id} ────────────

    [Fact]
    public async Task DeleteAuthor_ShouldReturn200_WhenAdminDeletesExistingAuthor()
    {
        var created = await CreateAuthorAsync(MakeCreateDto("To Delete", "French"));

        SetAdminToken();
        var response = await _client.DeleteAsync($"api/authors/delete/{created!.Id}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task DeleteAuthor_ShouldReturn404_WhenAuthorDoesNotExist()
    {
        SetAdminToken();

        var response = await _client.DeleteAsync("api/authors/delete/99999");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteAuthor_ShouldReturn400_WhenIdIsZero()
    {
        SetAdminToken();

        var response = await _client.DeleteAsync("api/authors/delete/0");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteAuthor_ShouldReturn403_WhenCustomerTriesToDelete()
    {
        SetCustomerToken();

        var response = await _client.DeleteAsync("api/authors/delete/1");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task DeleteAuthor_ShouldReturn401_WhenNoToken()
    {
        ClearToken();

        var response = await _client.DeleteAsync("api/authors/delete/1");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}