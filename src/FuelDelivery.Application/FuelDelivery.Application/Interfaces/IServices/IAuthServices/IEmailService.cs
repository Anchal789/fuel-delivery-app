namespace FuelDelivery.Application.Interfaces.IServices.IAuthServices
{
    public interface IEmailService
    {
        Task SendOtpEmailAsync(string toEmail, string userName, string otp);
    }
}
