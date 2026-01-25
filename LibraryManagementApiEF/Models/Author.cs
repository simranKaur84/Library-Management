using System.ComponentModel.DataAnnotations;

public class Author
{
    public int Id { get; set; }
    [Required]
    public string AuthorName { get; set; }
    public string? Nationality { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();

}