using BL_Reservation.Shared.DTOs.Users;
using BL_Reservation.Shared.Enums;
using BL_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BL_Reservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController(IUserService userService) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<ActionResult<List<UserDto>>> GetAll()
        {
            var users = await userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            if (!IsCurrentUserOrAdmin(id))
            {
                return Forbid();
            }

            var user = await userService.GetUserByIdAsync(id);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPut("{id:int}/profile")]
        public async Task<IActionResult> UpdateProfile(int id, [FromBody] UpdateUserProfileDto dto)
        {
            if (!IsCurrentUserOrAdmin(id))
            {
                return Forbid();
            }

            var updated = await userService.UpdateProfileAsync(id, dto);
            return updated ? NoContent() : NotFound();
        }

        [HttpPost("{id:int}/change-password")]
        public async Task<IActionResult> ChangePassword(int id, [FromBody] ChangePasswordDto dto)
        {
            if (!IsCurrentUserOrAdmin(id))
            {
                return Forbid();
            }

            var changed = await userService.ChangePasswordAsync(id, dto);
            return changed ? NoContent() : BadRequest("Current password is incorrect or user not found.");
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsCurrentUserOrAdmin(id))
            {
                return Forbid();
            }

            var deleted = await userService.DeleteUserAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/role")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> UpdateRole(int id, [FromBody] UserRole newRole)
        {
            var updated = await userService.UpdateUserRoleAsync(id, newRole);
            return updated ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/restore")]
        public async Task<IActionResult> Restore(int id)
        {
            if (!IsCurrentUserOrAdmin(id))
            {
                return Forbid();
            }

            var restored = await userService.RestoreUserAsync(id);
            return restored ? NoContent() : NotFound();
        }

        private bool IsCurrentUserOrAdmin(int targetUserId)
        {
            if (User.IsInRole(nameof(UserRole.Admin))) return true;

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(currentUserId, out int id) && id == targetUserId;
        }
    }
}
