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

        public async Task<AuthResultDto> VerifyEmailAsync(VerifyCodeRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/verify-email", request);
            var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();

            return result ?? AuthResultDto.Failure("An unexpected error occurred while verifying your email.");
        }

        public async Task<AuthResultDto> ResendVerificationCodeAsync(ResendCodeRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/resend-code", request);
            var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();

            return result ?? AuthResultDto.Failure("An unexpected error occurred while resending the code.");
        }

        public async Task<AuthResultDto> RequestAccountRecoveryAsync(ResendCodeRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/request-recovery", request);
            var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();

            return result ?? AuthResultDto.Failure("An unexpected error occurred while requesting account recovery.");
        }

        public async Task<AuthResultDto> ConfirmAccountRecoveryAsync(VerifyCodeRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/confirm-recovery", request);
            var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();

            return result ?? AuthResultDto.Failure("An unexpected error occurred while recovering your account.");
        }

        public async Task<AuthResultDto> ForgotPasswordAsync(ResendCodeRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/forgot-password", request);
            var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();

            return result ?? AuthResultDto.Failure("An unexpected error occurred.");
        }

        public async Task<AuthResultDto> ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            var response = await httpClient.PostAsJsonAsync("api/auth/reset-password", request);
            var result = await response.Content.ReadFromJsonAsync<AuthResultDto>();

            return result ?? AuthResultDto.Failure("An unexpected error occurred while resetting password.");
        }

        public async Task LogoutAsync()
        {
            await httpClient.PostAsync("api/auth/logout", null);
        }
    }
}
