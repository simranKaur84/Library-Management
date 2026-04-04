using LibraryManagementApiEF.Dtos.Auth;
using LibraryManagementApiEF.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementApiEF.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;

        public UsersController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("customers")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<UserListItemDto>>> GetCustomers()
        {
            var users = await _userManager.Users
                .AsNoTracking()
                .ToListAsync();

            var result = new List<UserListItemDto>();

            foreach (var user in users)
            {
                if (await _userManager.IsInRoleAsync(user, "Customer"))
                {
                    result.Add(new UserListItemDto
                    {
                        Id = user.Id,
                        Name = user.Name,
                        Email = user.Email ?? string.Empty,
                        Role = "Customer"
                    });
                }
            }

            return Ok(result);
        }
    }
}