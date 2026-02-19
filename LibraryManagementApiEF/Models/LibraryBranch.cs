using System.ComponentModel.DataAnnotations;

public class LibraryBranch
{
    [Required]
    public int Id { get; set; }
    [Required]
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? ContactNumber { get; set; }
    public string? WorkingHours { get; set; }
    public bool IsBranchActive { get; set; }
}