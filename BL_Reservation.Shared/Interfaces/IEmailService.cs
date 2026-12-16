using System;
using System.Collections.Generic;
using System.Text;

namespace BL_Reservation.Shared.Interfaces
{
    public interface IEmailService
    {
        Task SendVerificationCodeAsync(string toEmail, string firstName, string code, string purpose);
    }
}
