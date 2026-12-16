using BL_Reservation.Data;
using BL_Reservation.Entities;
using BL_Reservation.Security;
using BL_Reservation.Shared.DTOs.Auth;
using BL_Reservation.Shared.Enums;
using BL_Reservation.Shared.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;

namespace BL_Reservation.Services
{
    public class ServerAuthService(
    AppDbContext dbContext,
    IPasswordHasher passwordHasher,
    IEmailService emailService,
    IHttpContextAccessor httpContextAccessor) : IAuthService
    {
        public async Task<AuthResultDto> LoginAsync(LoginRequestDto request)
        {
            var httpContext = httpContextAccessor.HttpContext;
            if (httpContext is null)
            {
                return AuthResultDto.Failure("HTTP context is unavailable.");
            }

            var user = await dbContext.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == request.Email);

            if (user is null || !passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            {
                return AuthResultDto.Failure("Invalid email or password.");
            }

            if (user.IsDeleted)
            {
                return AuthResultDto.Failure(
                    "This account has been deactivated. You can recover it using a verification code.",
                    isAccountDeleted: true);
            }

            if (!user.IsEmailConfirmed)
            {
                return AuthResultDto.Failure(
                    "Please verify your email address before logging in.",
                    requiresEmailVerification: true);
            }

            user.LastLogin = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();

            var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.GivenName, user.FirstName),
            new(ClaimTypes.Surname, user.LastName),
            new(ClaimTypes.Role, user.Role.Name)
        };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await httpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = true });

            return AuthResultDto.Success();
        }

        public async Task<AuthResultDto> RegisterAsync(RegisterRequestDto request)
        {
            bool emailExists = await dbContext.Users.AnyAsync(u => u.Email == request.Email);
            if (emailExists)
            {
                return AuthResultDto.Failure("This email address is already registered.");
            }

            string code = GenerateSixDigitCode();

            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                PasswordHash = passwordHasher.HashPassword(request.Password),
                DateOfBirth = request.DateOfBirth,
                Street = request.Street,
                HouseNumber = request.HouseNumber,
                PostalCode = request.PostalCode,
                City = request.City,
                RoleId = (int)UserRole.User,
                IsEmailConfirmed = false,
                VerificationCode = code,
                VerificationCodeExpiresAt = DateTime.UtcNow.AddMinutes(15),
                CreatedAt = DateTime.UtcNow
            };

            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            await emailService.SendVerificationCodeAsync(
                user.Email,
                user.FirstName,
                code,
                "confirm your email address");

            return AuthResultDto.Success();
        }
        public async Task<AuthResultDto> VerifyEmailAsync(VerifyCodeRequestDto request)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user is null)
            {
                return AuthResultDto.Failure("User not found.");
            }

            if (user.IsEmailConfirmed)
            {
                return AuthResultDto.Success();
            }

            if (string.IsNullOrEmpty(user.VerificationCode) || user.VerificationCode != request.Code)
            {
                return AuthResultDto.Failure("Invalid verification code.");
            }

            if (!user.VerificationCodeExpiresAt.HasValue || user.VerificationCodeExpiresAt.Value < DateTime.UtcNow)
            {
                return AuthResultDto.Failure("Verification code has expired. Please request a new one.");
            }

            user.IsEmailConfirmed = true;
            user.VerificationCode = null;
            user.VerificationCodeExpiresAt = null;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return AuthResultDto.Success();
        }

        public async Task<AuthResultDto> ResendVerificationCodeAsync(ResendCodeRequestDto request)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user is null)
            {
                // Return generic success to prevent email enumeration
                return AuthResultDto.Success();
            }

            if (user.IsEmailConfirmed)
            {
                return AuthResultDto.Failure("This email address is already verified.");
            }

            string code = GenerateSixDigitCode();
            user.VerificationCode = code;
            user.VerificationCodeExpiresAt = DateTime.UtcNow.AddMinutes(15);
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            await emailService.SendVerificationCodeAsync(
                user.Email,
                user.FirstName,
                code,
                "confirm your email address");

            return AuthResultDto.Success();
        }

        public async Task<AuthResultDto> RequestAccountRecoveryAsync(ResendCodeRequestDto request)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user is null || !user.IsDeleted)
            {
                // Return generic success to prevent account enumeration
                return AuthResultDto.Success();
            }

            string code = GenerateSixDigitCode();
            user.VerificationCode = code;
            user.VerificationCodeExpiresAt = DateTime.UtcNow.AddMinutes(15);
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            await emailService.SendVerificationCodeAsync(
                user.Email,
                user.FirstName,
                code,
                "recover your deactivated account");

            return AuthResultDto.Success();
        }

        public async Task<AuthResultDto> ConfirmAccountRecoveryAsync(VerifyCodeRequestDto request)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user is null || !user.IsDeleted)
            {
                return AuthResultDto.Failure("No deactivated account found for this email.");
            }

            if (string.IsNullOrEmpty(user.VerificationCode) || user.VerificationCode != request.Code)
            {
                return AuthResultDto.Failure("Invalid verification code.");
            }

            if (!user.VerificationCodeExpiresAt.HasValue || user.VerificationCodeExpiresAt.Value < DateTime.UtcNow)
            {
                return AuthResultDto.Failure("Verification code has expired. Please request a new one.");
            }

            user.IsDeleted = false;
            user.IsEmailConfirmed = true;
            user.VerificationCode = null;
            user.VerificationCodeExpiresAt = null;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return AuthResultDto.Success();
        }

        public async Task<AuthResultDto> ForgotPasswordAsync(ResendCodeRequestDto request)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user is null || user.IsDeleted)
            {
                // Generic success to avoid leaking registered emails
                return AuthResultDto.Success();
            }

            string code = GenerateSixDigitCode();
            user.VerificationCode = code;
            user.VerificationCodeExpiresAt = DateTime.UtcNow.AddMinutes(15);
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();

            await emailService.SendVerificationCodeAsync(
                user.Email,
                user.FirstName,
                code,
                "reset your password");

            return AuthResultDto.Success();
        }

        public async Task<AuthResultDto> ResetPasswordAsync(ResetPasswordRequestDto request)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == request.Email);
            if (user is null || user.IsDeleted)
            {
                return AuthResultDto.Failure("Invalid email or verification code.");
            }

            if (string.IsNullOrEmpty(user.VerificationCode) || user.VerificationCode != request.Code)
            {
                return AuthResultDto.Failure("Invalid verification code.");
            }

            if (!user.VerificationCodeExpiresAt.HasValue || user.VerificationCodeExpiresAt.Value < DateTime.UtcNow)
            {
                return AuthResultDto.Failure("Verification code has expired. Please request a new one.");
            }

            user.PasswordHash = passwordHasher.HashPassword(request.NewPassword);
            user.VerificationCode = null;
            user.VerificationCodeExpiresAt = null;
            user.IsEmailConfirmed = true;
            user.UpdatedAt = DateTime.UtcNow;

            await dbContext.SaveChangesAsync();
            return AuthResultDto.Success();
        }


        public async Task LogoutAsync()
        {
            var httpContext = httpContextAccessor.HttpContext;
            if (httpContext is not null)
            {
                await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        }

        private static string GenerateSixDigitCode()
        {
            return RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        }
    }

}
