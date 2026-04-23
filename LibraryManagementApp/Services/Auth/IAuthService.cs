using LibraryManagementApp.Dtos.Auth;

namespace LibraryManagementApp.Services.Auth;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto, CancellationToken ct = default);
    Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default);
    Task<AuthResponseDto?> ExternalLoginAsync(ExternalLoginDto dto, CancellationToken ct = default);
}