using BL_Reservation.Shared.DTOs.Auth;
using BL_Reservation.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_Reservation.Client.Services
{
    public class ClientAuthService(HttpClient httpClient) : IAuthService
    {
        public async Task<AuthResultDto> LoginAsync(LoginRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/login", request);
            var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();

            return result ?? AuthResultDto.Failure("An unexpected error occurred during login.");
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/register", request);
            var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();

            return result ?? AuthResultDto.Failure("An unexpected error occurred during registration.");
        }

        public async Task LogoutAsync()
        {
            await httpClient.PostAsync("api/auth/logout", null);
        }
    }
}
