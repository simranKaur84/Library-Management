using System.Text;
using LibraryManagementApiEF;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

public class CustomWebApplicationFactory : WebApplicationFactory<LibraryManagementApiEF.Program>
{
    public const string TestJwtKey = "TestSuperSecretKeyForIntegrationTests123!";
    public const string TestJwtIssuer = "LibraryApp";
    public const string TestJwtAudience = "LibraryAppUsers";

    // ✅ Fixed name so all requests in a test session share the same DB
    private readonly string _dbName = "TestDb_" + Guid.NewGuid();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // ── Remove EF Core / SQLite ───────────────────
            var descriptorsToRemove = services
                .Where(d =>
                    d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                    d.ServiceType == typeof(DbContextOptions) ||
                    d.ServiceType.FullName?.Contains("EntityFrameworkCore") == true ||
                    d.ServiceType == typeof(AppDbContext))
                .ToList();

            foreach (var descriptor in descriptorsToRemove)
                services.Remove(descriptor);

            // ✅ Use _dbName (same value for all requests in this factory instance)
            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));

            // ── Remove existing JWT Bearer auth ───────────
            var jwtDescriptors = services
                .Where(d =>
                    d.ServiceType == typeof(IConfigureOptions<JwtBearerOptions>) ||
                    d.ServiceType.FullName?.Contains("JwtBearer") == true)
                .ToList();

            foreach (var descriptor in jwtDescriptors)
                services.Remove(descriptor);

            // ── Re-register JWT Bearer with test key ──────
            services.Configure<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = TestJwtIssuer,
                        ValidAudience = TestJwtAudience,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(TestJwtKey)),
                        RoleClaimType = System.Security.Claims.ClaimTypes.Role,
                        NameClaimType = System.Security.Claims.ClaimTypes.Name
                    };
                });
        });

        builder.UseEnvironment("Development");
    }
}