using BL_Reservation.Shared.DTOs.Users;
using BL_Reservation.Shared.Enums;
using BL_Reservation.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Reservation.Client.Services
{
    public class ClientUserService(HttpClient httpClient) : IUserService
    {
        public async Task<List<UserDto>> GetAllUsersAsync()
        {
            return await httpClient.GetFromJsonAsync<List<UserDto>>("api/users") ?? [];
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            return await httpClient.GetFromJsonAsync<UserDto>($"api/users/{id}");
        }

        public async Task<bool> UpdateProfileAsync(int userId, UpdateUserProfileDto dto)
        {
            var response = await httpClient.PutAsJsonAsync($"api/users/{userId}/profile", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var response = await httpClient.PostAsJsonAsync($"api/users/{userId}/change-password", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            var response = await httpClient.DeleteAsync($"api/users/{userId}");
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateUserRoleAsync(int userId, UserRole newRole)
        {
            var response = await httpClient.PatchAsJsonAsync($"api/users/{userId}/role", newRole);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RestoreUserAsync(int userId)
        {
            var response = await httpClient.PatchAsync($"api/users/{userId}/restore", null);
            return response.IsSuccessStatusCode;
        }

    }
}
