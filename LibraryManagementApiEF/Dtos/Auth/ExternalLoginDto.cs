namespace LibraryManagementApiEF.Dtos.Auth
{
    public class ExternalLoginDto
    {
        public string Provider { get; set; } = string.Empty; // "Google" or "Facebook"
        public string Email { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}