using LibraryManagementApiEF.Dtos.Auth;
using LibraryManagementApiEF.Models;
using Microsoft.AspNetCore.Identity;

namespace LibraryManagementApiEF.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager; // ✅ Added
        private readonly ITokenService _tokenService;

        public AuthService(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            RoleManager<IdentityRole<int>> roleManager, // ✅ Added
            ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager; // ✅ Added
            _tokenService = tokenService;
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return null;

            var user = new AppUser
            {
                Name = dto.Name,
                UserName = dto.Email,
                Email = dto.Email,
                IsActive = true
            };

            var createResult = await _userManager.CreateAsync(user, dto.Password);
            if (!createResult.Succeeded)
                return null;

            var roleResult = await _userManager.AddToRoleAsync(user, "Customer");
            if (!roleResult.Succeeded)
                return null;

            var roles = (await _userManager.GetRolesAsync(user)).ToList();
            var token = _tokenService.CreateToken(user, roles, out var expiresAtUtc);

            return new AuthResponseDto(
                user.Id,
                user.Name,
                user.Email ?? string.Empty,
                roles.FirstOrDefault() ?? "Customer",
                token,
                expiresAtUtc
            );
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null || !user.IsActive)
                return null;

            var passwordResult = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!passwordResult.Succeeded)
                return null;

            var roles = (await _userManager.GetRolesAsync(user)).ToList();
            var token = _tokenService.CreateToken(user, roles, out var expiresAtUtc);

            return new AuthResponseDto(
                user.Id,
                user.Name,
                user.Email ?? string.Empty,
                roles.FirstOrDefault() ?? "Customer",
                token,
                expiresAtUtc
            );
        }

        public async Task<AuthResponseDto?> ExternalLoginAsync(ExternalLoginDto dto)
        {
            // 1. Find or create the user
            var user = await _userManager.FindByEmailAsync(dto.Email);

            if (user == null)
            {
                // First time logging in via Google/Facebook — create the account
                user = new AppUser
                {
                    Name = dto.Name,
                    UserName = dto.Email,
                    Email = dto.Email,
                    EmailConfirmed = true, // trusted — came from OAuth provider
                    IsActive = true
                };

                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                    return null;

                // Link the external provider so duplicate accounts aren't created
                await _userManager.AddLoginAsync(user, new UserLoginInfo(
                    dto.Provider,
                    dto.Email,
                    dto.Provider
                ));
            }

            // 2. Ensure the Customer role exists
            if (!await _roleManager.RoleExistsAsync("Customer"))
                await _roleManager.CreateAsync(new IdentityRole<int>("Customer"));

            // 3. Assign Customer role if not already assigned
            if (!await _userManager.IsInRoleAsync(user, "Customer"))
                await _userManager.AddToRoleAsync(user, "Customer");

            // 4. Generate JWT exactly like Login/Register do
            var roles = (await _userManager.GetRolesAsync(user)).ToList();
            var token = _tokenService.CreateToken(user, roles, out var expiresAtUtc);

            return new AuthResponseDto(
                user.Id,
                user.Name,
                user.Email ?? string.Empty,
                roles.FirstOrDefault() ?? "Customer",
                token,
                expiresAtUtc
            );
        }
    }
}