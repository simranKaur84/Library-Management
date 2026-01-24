using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class Book
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Title { get; set; }

    //Foreign Key
    [Required]
    public int AuthorId { get; set; }
    [ForeignKey(nameof(AuthorId))]
    public Author Author { get; set; }

    [Required]
    public string ISBN { get; set; }
    public string? Genre { get; set; }
    public double Price { get; set; }
    public int NumberOfCopies { get; set; }
    public string? Edition { get; set; }
    public bool IsAvailableForBorrowing => NumberOfCopies > 0;

    public string getBorrowingStatus()
    {
        return NumberOfCopies > 0 ? "Available for borrowing" : "Not available for borrowing";
    }
}