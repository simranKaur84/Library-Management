using LibraryManagementApiEF.Models;

namespace LibraryManagementApiEF.Services.Auth
{
    public interface ITokenService
    {
        string CreateToken(AppUser user, List<string> roles, out DateTime expiresAtUtc);
    }
}