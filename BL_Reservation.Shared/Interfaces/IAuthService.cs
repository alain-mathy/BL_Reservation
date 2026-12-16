using BL_Reservation.Shared.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Reservation.Shared.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResultDto> LoginAsync(LoginRequestDto request);
        Task<AuthResultDto> RegisterAsync(RegisterRequestDto request);
        Task<AuthResultDto> VerifyEmailAsync(VerifyCodeRequestDto request);
        Task<AuthResultDto> ResendVerificationCodeAsync(ResendCodeRequestDto request);
        Task<AuthResultDto> RequestAccountRecoveryAsync(ResendCodeRequestDto request);
        Task<AuthResultDto> ConfirmAccountRecoveryAsync(VerifyCodeRequestDto request);
        Task<AuthResultDto> ForgotPasswordAsync(ResendCodeRequestDto request);
        Task<AuthResultDto> ResetPasswordAsync(ResetPasswordRequestDto request);
        Task LogoutAsync();
    }
}
