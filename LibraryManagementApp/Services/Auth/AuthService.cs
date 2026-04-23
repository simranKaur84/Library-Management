using LibraryManagementApp.Dtos.Auth;
using LibraryManagementApp.Helpers;

namespace LibraryManagementApp.Services.Auth;

public class AuthService : IAuthService
{
    private readonly IApiHelper _apiHelper;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IApiHelper apiHelper, ILogger<AuthService> logger)
    {
        _apiHelper = apiHelper;
        _logger = logger;
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
    {
        var url = ApiUrls.Auth.Login();
        _logger.LogInformation("MVC calling API login: {Url} for {Email}", url, loginDto.Email);

        var result = await _apiHelper.PostAsync<LoginDto, AuthResponseDto>(url, loginDto, ct);

        if (result == null)
            _logger.LogWarning("Login failed for email: {Email}", loginDto.Email);
        else
            _logger.LogInformation("Login success for email: {Email}", result.Email);

        return result;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
    {
        var url = ApiUrls.Auth.Register();
        _logger.LogInformation("MVC calling API register: {Url} for {Email}", url, registerDto.Email);

        var result = await _apiHelper.PostAsync<RegisterDto, AuthResponseDto>(url, registerDto, ct);

        if (result == null)
            _logger.LogWarning("Registration failed for email: {Email}", registerDto.Email);
        else
            _logger.LogInformation("Registration success for email: {Email}", result.Email);

        return result;
    }

    public async Task<AuthResponseDto?> ExternalLoginAsync(ExternalLoginDto dto, CancellationToken ct = default)
    {
        var url = ApiUrls.Auth.ExternalLogin();
        _logger.LogInformation("MVC calling API external login: {Url} for {Email}", url, dto.Email);

        var result = await _apiHelper.PostAsync<ExternalLoginDto, AuthResponseDto>(url, dto, ct);

        if (result == null)
            _logger.LogWarning("External login failed for email: {Email}", dto.Email);
        else
            _logger.LogInformation("External login success for email: {Email}", result.Email);

        return result;
    }
}