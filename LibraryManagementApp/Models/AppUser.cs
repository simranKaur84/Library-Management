using Microsoft.AspNetCore.Identity;

namespace LibraryManagementApp.Models
{
    public class AppUser : IdentityUser<int>
    {
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public List<Borrowing> Borrowings { get; set; } = new();
    }
}