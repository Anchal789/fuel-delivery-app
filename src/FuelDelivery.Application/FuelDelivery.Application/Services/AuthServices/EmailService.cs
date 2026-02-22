using FuelDelivery.Application.Interfaces.IServices.IAuthServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace FuelDelivery.Application.Services.AuthServices
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration config, ILogger<EmailService> logger)
        {
            _config = config;
            _logger = logger;
        }

        public async Task SendOtpEmailAsync(string toEmail, string userName, string otp)
        {
            var smtp = _config.GetSection("Email");

            var host = smtp["Host"];
            var portStr = smtp["Port"];
            var username = smtp["Username"];
            var password = smtp["Password"];
            var fromEmail = smtp["FromEmail"];
            var fromName = smtp["FromName"];

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(portStr) ||
                string.IsNullOrWhiteSpace(fromEmail))
            {
                throw new InvalidOperationException("Email configuration is missing.");
            }

            using var client = new SmtpClient(host, int.Parse(portStr))
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = true
            };

            var body = $"""
        <h2>Verify Your Email</h2>
        <p>Hi {userName}, your one-time verification code is:</p>
        <h1 style="letter-spacing:6px">{otp}</h1>
        <p>This code expires in <strong>5 minutes</strong>.</p>
        """;

            var mail = new MailMessage
            {
                From = new MailAddress(fromEmail, fromName ?? "FuelDelivery"),
                Subject = "Your Verification Code",
                Body = body,
                IsBodyHtml = true
            };

            mail.To.Add(toEmail);

            await client.SendMailAsync(mail);

            _logger.LogInformation("OTP email sent to {Email}", toEmail);
        }
    }
}
