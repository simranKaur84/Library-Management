using LibraryManagementApiEF.Dtos.Auth;

namespace LibraryManagementApiEF.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto?> LoginAsync(LoginDto dto);
        Task<AuthResponseDto?> ExternalLoginAsync(ExternalLoginDto dto); 
    }
}