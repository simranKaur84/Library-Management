using System.Security.Claims;
using LibraryManagementApp.Dtos.Auth;
using LibraryManagementApp.Models;
using LibraryManagementApp.Services.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string? returnUrl = null)
        {
            var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            return Challenge(properties, provider);
        }

        
        [HttpGet]
        public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null)
        {
            // ✅ Read from "External" scheme — that's where Google/Facebook lands
            var externalResult = await HttpContext.AuthenticateAsync("External");

            if (!externalResult.Succeeded || externalResult.Principal == null)
            {
                Console.WriteLine("External auth failed: " + externalResult.Failure?.Message);
                return RedirectToAction(nameof(LocalLogin));
            }

            var email = externalResult.Principal.FindFirstValue(ClaimTypes.Email);

            var name = externalResult.Principal.FindFirstValue(ClaimTypes.GivenName)
                    ?? externalResult.Principal.FindFirstValue(ClaimTypes.Name)
                    ?? externalResult.Principal.FindFirstValue("name")
                    ?? email;

            var provider = externalResult.Properties?.Items
                            .FirstOrDefault(x => x.Key == ".AuthScheme").Value
                        ?? "External";

            Console.WriteLine($"External login: provider={provider}, email={email}, name={name}");

            if (string.IsNullOrWhiteSpace(email))
            {
                Console.WriteLine("No email returned from provider.");
                return RedirectToAction(nameof(LocalLogin));
            }

            var dto = new ExternalLoginDto
            {
                Provider = provider,
                Email    = email,
                Name     = name ?? email
            };

            var result = await _authService.ExternalLoginAsync(dto);

            if (result == null)
            {
                Console.WriteLine("API ExternalLoginAsync returned null.");
                return RedirectToAction(nameof(LocalLogin));
            }

            var cleanToken = result.Token.Trim().Trim('"');
            cleanToken = new string(cleanToken
                .Where(c => !char.IsWhiteSpace(c) && !char.IsControl(c))
                .ToArray());

            HttpContext.Session.SetString("AccessToken", cleanToken);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,           result.Name),
                new Claim(ClaimTypes.Email,          result.Email),
                new Claim(ClaimTypes.Role,           result.Role),
                new Claim(ClaimTypes.NameIdentifier, result.Id.ToString()),
                new Claim("AccessToken",             cleanToken)
            };

            var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            // ✅ Clean up the temporary External cookie
            await HttpContext.SignOutAsync("External");

            return LocalRedirect(returnUrl ?? "/");
        }
        [HttpGet]
        public IActionResult LocalLogin()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LocalLogin(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var loginDto = new LoginDto(model.Email, model.Password);
            var result = await _authService.LoginAsync(loginDto);

            if (result == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            var cleanToken = result.Token.Trim().Trim('"');
            cleanToken = new string(cleanToken
                .Where(c => !char.IsWhiteSpace(c) && !char.IsControl(c))
                .ToArray());

            HttpContext.Session.SetString("AccessToken", cleanToken);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,  result.Name),
                new Claim(ClaimTypes.Email, result.Email),
                new Claim(ClaimTypes.Role,  result.Role),
                new Claim("AccessToken",    cleanToken)
            };

            var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var registerDto = new RegisterDto(model.Name, model.Email, model.Password);
            var result = await _authService.RegisterAsync(registerDto);

            if (result == null)
            {
                ModelState.AddModelError("", "Registration failed. Email may already exist.");
                return View(model);
            }

            var cleanToken = result.Token.Trim().Trim('"');
            cleanToken = new string(cleanToken
                .Where(c => !char.IsWhiteSpace(c) && !char.IsControl(c))
                .ToArray());

            HttpContext.Session.SetString("AccessToken", cleanToken);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,           result.Name),
                new Claim(ClaimTypes.Email,          result.Email),
                new Claim(ClaimTypes.Role,           result.Role),
                new Claim(ClaimTypes.NameIdentifier, result.Id.ToString()),
                new Claim("AccessToken",             cleanToken)
            };

            var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Remove("AccessToken");
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}