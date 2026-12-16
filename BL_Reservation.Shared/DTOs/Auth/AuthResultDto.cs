using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Reservation.Shared.DTOs.Auth
{
    public class AuthResultDto
    {
        public bool Succeeded { get; set; }
        public string? ErrorMessage { get; set; }
        public bool RequiresEmailVerification { get; set; }
        public bool IsAccountDeleted { get; set; }

        public static AuthResultDto Success() => new() { Succeeded = true };

        public static AuthResultDto Failure(
            string error,
            bool requiresEmailVerification = false,
            bool isAccountDeleted = false) => new()
            {
                Succeeded = false,
                ErrorMessage = error,
                RequiresEmailVerification = requiresEmailVerification,
                IsAccountDeleted = isAccountDeleted
            };
    }

}
