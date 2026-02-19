using System.ComponentModel.DataAnnotations;
using LibraryManagementApp.Dtos.Author;

public class CreateBookViewModel
{
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string ISBN { get; set; } = string.Empty;

    [Required]
    public string Genre { get; set; } = string.Empty;

    [Range(0,100000)]
    public decimal Price { get; set; }

    [Range(0,100000)]
    public int NumberOfCopies { get; set; }

    public string? Edition { get; set; }

    [Required(ErrorMessage ="Select atleast one author.")]
    public List<int> SelectedAuthorIds { get; set; } = new();

    public List<AuthorDto> AuthorsList { get; set; } = new();
}