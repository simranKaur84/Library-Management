using LibraryManagementApp.Dtos.Auth;

namespace LibraryManagementApp.Services.User
{
    public interface IUserService
    {
        Task<List<UserListItemDto>> GetAllUsersAsync();
    }
}