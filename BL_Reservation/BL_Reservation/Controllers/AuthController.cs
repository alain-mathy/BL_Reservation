using BL_Reservation.Shared.DTOs.Auth;
using BL_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_Reservation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        public async Task<ActionResult<AuthResultDto>> Login([FromBody] LoginRequestDto request)
        {
            var result = await authService.LoginAsync(request);
            if (!result.Succeeded)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResultDto>> Register([FromBody] RegisterRequestDto request)
        {
            var result = await authService.RegisterAsync(request);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("verify-email")]
        public async Task<ActionResult<AuthResultDto>> VerifyEmail([FromBody] VerifyCodeRequestDto request)
        {
            var result = await authService.VerifyEmailAsync(request);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("resend-code")]
        public async Task<ActionResult<AuthResultDto>> ResendCode([FromBody] ResendCodeRequestDto request)
        {
            var result = await authService.ResendVerificationCodeAsync(request);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("request-recovery")]
        public async Task<ActionResult<AuthResultDto>> RequestRecovery([FromBody] ResendCodeRequestDto request)
        {
            var result = await authService.RequestAccountRecoveryAsync(request);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("confirm-recovery")]
        public async Task<ActionResult<AuthResultDto>> ConfirmRecovery([FromBody] VerifyCodeRequestDto request)
        {
            var result = await authService.ConfirmAccountRecoveryAsync(request);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("forgot-password")]
        public async Task<ActionResult<AuthResultDto>> ForgotPassword([FromBody] ResendCodeRequestDto request)
        {
            var result = await authService.ForgotPasswordAsync(request);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [HttpPost("reset-password")]
        public async Task<ActionResult<AuthResultDto>> ResetPassword([FromBody] ResetPasswordRequestDto request)
        {
            var result = await authService.ResetPasswordAsync(request);
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }


        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await authService.LogoutAsync();
            return Ok();
        }
    }
}
