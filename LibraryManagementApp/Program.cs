using LibraryManagementApp.Helpers;
using LibraryManagementApp.Services.Auth;
using LibraryManagementApp.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using LibraryManagementApp.Services.Author;
using LibraryManagementApp.Services.Book;
using LibraryManagementApp.Services.Customer;
using LibraryManagementApp.Services.LibraryBranch;
using LibraryManagementApp.Services.Borrowing;
using LibraryManagementApp.Services.User;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromHours(2);
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme          = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultSignInScheme    = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.LoginPath        = "/Account/LocalLogin";
    options.AccessDeniedPath = "/Account/AccessDenied";
})
.AddCookie("External", options =>
{
    options.Cookie.Name = ".External";
})
.AddGoogle("Google", options =>
{
    options.ClientId     = builder.Configuration["Authentication:Google:ClientId"]!;
    options.ClientSecret = builder.Configuration["Authentication:Google:ClientSecret"]!;
    options.SignInScheme = "External";
})
.AddFacebook("Facebook", options =>
{
    options.AppId        = builder.Configuration["Authentication:Facebook:AppId"]!;
    options.AppSecret    = builder.Configuration["Authentication:Facebook:AppSecret"]!;
    options.CallbackPath = "/signin-facebook";
    options.SignInScheme = "External";
});

builder.Services.AddAuthorization();

var apiBaseUrl = builder.Configuration["Api:BaseUrl"]
                 ?? throw new InvalidOperationException("Api:BaseUrl is not configured.");

builder.Services.AddHttpClient<IApiHelper, ApiHelper>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
});
builder.Services.AddHttpClient<IBorrowingService, BorrowingService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5044/");
});
builder.Services.AddHttpClient<IUserService, UserService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:5044/");
});

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ILibraryBranchService, LibraryBranchService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


app.UseStatusCodePagesWithReExecute("/Home/Error");

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();