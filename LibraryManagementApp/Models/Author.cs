using System.ComponentModel.DataAnnotations;

public class Author
{
    [Required]
    public int AuthorId { get; set; }
    [Required]
    public string AuthorName { get; set; }
    public string? Nationality { get; set; }

}