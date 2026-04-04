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

            Console.WriteLine("RAW LOGIN TOKEN = " + cleanToken);
            Console.WriteLine("TOKEN LENGTH = " + cleanToken.Length);
            Console.WriteLine("TOKEN PART COUNT = " + cleanToken.Split('.').Length);

            HttpContext.Session.SetString("AccessToken", cleanToken);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, result.Name),
                new Claim(ClaimTypes.Email, result.Email),
                new Claim(ClaimTypes.Role, result.Role),
                new Claim("AccessToken", cleanToken)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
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

            Console.WriteLine("RAW REGISTER TOKEN = " + cleanToken);
            Console.WriteLine("TOKEN LENGTH = " + cleanToken.Length);
            Console.WriteLine("TOKEN PART COUNT = " + cleanToken.Split('.').Length);

            HttpContext.Session.SetString("AccessToken", cleanToken);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, result.Name),
                new Claim(ClaimTypes.Email, result.Email),
                new Claim(ClaimTypes.Role, result.Role),
                new Claim(ClaimTypes.NameIdentifier, result.Id.ToString()),
                new Claim("AccessToken", cleanToken)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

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
