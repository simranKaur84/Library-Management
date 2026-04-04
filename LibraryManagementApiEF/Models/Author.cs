using System.ComponentModel.DataAnnotations;
using LibraryManagementApiEF.Models;
public class Author
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    public string? Nationality { get; set; }
    public ICollection<Book> Books { get; set; } = new List<Book>();
}