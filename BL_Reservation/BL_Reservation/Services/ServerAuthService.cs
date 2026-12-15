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

namespace BL_Reservation.Services
{
    public class ServerAuthService(
    AppDbContext dbContext,
    IPasswordHasher passwordHasher,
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

            if (!user.IsEmailConfirmed)
            {
                return AuthResultDto.Failure("Please confirm your email address before logging in.");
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
            bool emailExists = await dbContext.Users
                .IgnoreQueryFilters()
                .AnyAsync(u => u.Email == request.Email);

            if (emailExists)
            {
                return AuthResultDto.Failure("This email address is already registered.");
            }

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
                CreatedAt = DateTime.UtcNow
            };

            dbContext.Users.Add(user);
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
    }
}
