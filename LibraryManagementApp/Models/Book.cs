using System.ComponentModel.DataAnnotations;

public class Book
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Title { get; set; } = string.Empty;
    [Required]
    public int AuthorId { get; set; } 
    [Required]
    public string AuthorName { get; set; } = string.Empty;
    [Required]
    public string ISBN { get; set; } = string.Empty;
    public string? Genre { get; set; }
    public double Price { get; set; }
    public int NumberOfCopies { get; set; }
    public string? Edition { get; set; }
    public bool IsAvailableForBorrowing { get; set; }
    public ICollection<Author>? Authors { get; set; }
    public string getBorrowingStatus()
    {
        return NumberOfCopies > 0 ? "Available for borrowing" : "Not available for borrowing";
    }
}