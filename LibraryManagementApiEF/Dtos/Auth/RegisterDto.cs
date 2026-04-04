namespace LibraryManagementApiEF.Dtos.Auth
{
    public record RegisterDto(
        string Name,
        string Email,
        string Password
    );
}