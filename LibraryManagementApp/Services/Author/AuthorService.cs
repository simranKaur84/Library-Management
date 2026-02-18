using Microsoft.Extensions.Logging;
using System; 
namespace LibraryManagementApp.Services.Author;

public class AuthorService : IAuthorService
{
    private readonly ILogger<AuthorService> _logger;
    public AuthorService(ILogger<AuthorService> logger)
    {
        _logger = logger;
    }

    public void doSomething()
    {
        _logger.LogInformation($"About page visited at {DateTime.UtcNow.ToLongTimeString()}");
        _logger.LogWarning("This is a warning message.");
        _logger.LogError("This is an error message.");
    }
}