using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class Book
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; }

    [Required]
    public string ISBN { get; set; }
    public string? Genre { get; set; }
    public double Price { get; set; }
    public int NumberOfCopies { get; set; }
    public string? Edition { get; set; }
    public bool IsAvailableForBorrowing => NumberOfCopies > 0;
    public ICollection<BookAuthor> MyProperty { get; set; }

    public string getBorrowingStatus()
    {
        return NumberOfCopies > 0 ? "Available for borrowing" : "Not available for borrowing";
    }
}