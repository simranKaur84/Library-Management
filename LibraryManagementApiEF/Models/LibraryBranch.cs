using System.ComponentModel.DataAnnotations;

public class LibraryBranch
{
    [Required]
    public int LibraryBranchId { get; set; }
    [Required]
    public string LibraryBranchName { get; set; }
    public string? Address { get; set; }
    public string? ContactNumber { get; set; }
    public string? WorkingHours { get; set; }
}