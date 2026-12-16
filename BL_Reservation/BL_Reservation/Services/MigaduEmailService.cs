using BL_Reservation.Configuration;
using BL_Reservation.Shared.Interfaces;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace BL_Reservation.Services
{
    public class MigaduEmailService(IOptions<EmailSettings> emailOptions) : IEmailService
    {
        private readonly EmailSettings _settings = emailOptions.Value;

        public async Task SendVerificationCodeAsync(string toEmail, string firstName, string code, string purpose)
        {
            string subject = $"Your Verification Code: {code}";
            string body = $"""
            <div style="font-family: Arial, sans-serif; max-width: 500px; margin: 0 auto; padding: 20px; border: 1px solid #e0e0e0; border-radius: 8px;">
                <h2 style="color: #0d6efd; margin-top: 0;">ResourceBooking Verification</h2>
                <p>Hello {WebUtility.HtmlEncode(firstName)},</p>
                <p>You requested a verification code to <strong>{WebUtility.HtmlEncode(purpose)}</strong>.</p>
                <div style="background-color: #f8f9fa; padding: 15px; text-align: center; border-radius: 6px; margin: 20px 0;">
                    <span style="font-size: 28px; font-weight: bold; letter-spacing: 6px; color: #212529;">{code}</span>
                </div>
                <p style="color: #6c757d; font-size: 13px;">This code will expire in 15 minutes. If you did not request this, please ignore this email.</p>
            </div>
            """;

            using var message = new MailMessage
            {
                From = new MailAddress(_settings.From, "ResourceBooking"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            message.To.Add(toEmail);

            using var smtpClient = new SmtpClient(_settings.Host, _settings.Port)
            {
                Credentials = new NetworkCredential(_settings.Username, _settings.Password),
                EnableSsl = true
            };

            await smtpClient.SendMailAsync(message);
        }
    }
}
