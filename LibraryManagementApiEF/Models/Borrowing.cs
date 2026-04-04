namespace LibraryManagementApiEF.Models
{
    public class Borrowing
    {
        public int Id { get; set; }

        public int AppUserId { get; set; }
        public AppUser AppUser { get; set; } = null!;

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public DateTime BorrowedOnUtc { get; set; } = DateTime.UtcNow;
        public DateTime? ReturnedOnUtc { get; set; }

        public bool IsReturned { get; set; } = false;
    }
}
