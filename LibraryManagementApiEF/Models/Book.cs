using System.ComponentModel.DataAnnotations;

namespace LibraryManagementApiEF.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public int AuthorId { get; set; } = 3; // Default to 3 for testing

        public string AuthorName { get; set; } = string.Empty;

        public string ISBN { get; set; } = string.Empty;

        public string? Genre { get; set; }

        public double Price { get; set; }

        public int NumberOfCopies { get; set; }

        public string? Edition { get; set; }

        public bool IsAvailableForBorrowing => NumberOfCopies > 0;

        public ICollection<Author>? Authors { get; set; }

        public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();

        public string GetBorrowingStatus()
        {
            return NumberOfCopies > 0
                ? "Available for borrowing"
                : "Not available for borrowing";
        }
    }
}