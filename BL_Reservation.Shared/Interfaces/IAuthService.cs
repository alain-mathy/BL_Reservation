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
        Task LogoutAsync();
    }
}
