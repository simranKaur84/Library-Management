using System.ComponentModel.DataAnnotations;

public class Customer
{
    [Required]
    public int CustomerId { get; set; }
    [Required]
    public string FirstName { get; set; }
    [Required]
    public string LastName { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string ContactNumber { get; set; }
    [Required]
    public string LibraryCardId { get; set; }
    public string Password { get; set; }
    public bool IsActive { get; set; }
}