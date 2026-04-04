namespace LibraryManagementApp.Dtos.Auth
{
    public record AuthResponseDto(
        int Id,
        string Name,
        string Email,
        string Role,
        string Token,
        DateTime ExpiresAtUtc
    );
}