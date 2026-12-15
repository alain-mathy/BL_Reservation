using BL_Reservation.Data;
using BL_Reservation.Security;
using BL_Reservation.Shared.DTOs.Users;
using BL_Reservation.Shared.Enums;
using BL_Reservation.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_Reservation.Services
{
    public class ServerUserService(
    AppDbContext dbContext,
    IPasswordHasher passwordHasher) : IUserService
    {
        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            return await dbContext.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .OrderBy(u => u.LastName)
                .ThenBy(u => u.FirstName)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    IsEmailConfirmed = u.IsEmailConfirmed,
                    ImageUrl = u.ImageUrl,
                    DateOfBirth = u.DateOfBirth,
                    Street = u.Street,
                    HouseNumber = u.HouseNumber,
                    PostalCode = u.PostalCode,
                    City = u.City,
                    CreatedAt = u.CreatedAt,
                    LastLogin = u.LastLogin,
                    IsDeleted = u.IsDeleted,
                    RoleId = u.RoleId,
                    RoleName = u.Role.Name
                })
                .ToListAsync();
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            return await dbContext.Users
                .AsNoTracking()
                .Include(u => u.Role)
                .Where(u => u.Id == id)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    IsEmailConfirmed = u.IsEmailConfirmed,
                    ImageUrl = u.ImageUrl,
                    DateOfBirth = u.DateOfBirth,
                    Street = u.Street,
                    HouseNumber = u.HouseNumber,
                    PostalCode = u.PostalCode,
                    City = u.City,
                    CreatedAt = u.CreatedAt,
                    LastLogin = u.LastLogin,
                    IsDeleted = u.IsDeleted,
                    RoleId = u.RoleId,
                    RoleName = u.Role.Name
                })
                .FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateProfileAsync(int userId, UpdateUserProfileDto dto)
        {
            var user = await dbContext.Users.FindAsync(userId);
            if (user is null) return false;

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.ImageUrl = dto.ImageUrl;
            user.DateOfBirth = dto.DateOfBirth;
            user.Street = dto.Street;
            user.HouseNumber = dto.HouseNumber;
            user.PostalCode = dto.PostalCode;
            user.City = dto.City;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await dbContext.Users.FindAsync(userId);
            if (user is null) return false;

            if (!passwordHasher.VerifyPassword(dto.CurrentPassword, user.PasswordHash))
            {
                return false;
            }

            user.PasswordHash = passwordHasher.HashPassword(dto.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var user = await dbContext.Users.FindAsync(userId);
            if (user is null) return false;

            user.IsDeleted = true;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateUserRoleAsync(int userId, UserRole newRole)
        {
            var user = await dbContext.Users.FindAsync(userId);
            if (user is null || user.IsDeleted) return false;

            user.RoleId = (int)newRole;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreUserAsync(int userId)
        {
            var user = await dbContext.Users.FindAsync(userId);
            if (user is null || !user.IsDeleted) return false;

            user.IsDeleted = false;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return true;
        }

    }
}
