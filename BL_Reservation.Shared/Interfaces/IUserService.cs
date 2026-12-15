using BL_Reservation.Shared.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Reservation.Shared.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<bool> UpdateProfileAsync(int userId, UpdateUserProfileDto dto);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task<bool> DeleteUserAsync(int userId);
    }
}
