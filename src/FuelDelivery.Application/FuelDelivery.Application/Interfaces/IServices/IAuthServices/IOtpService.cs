// FuelDelivery.Application/Interfaces/IServices/IAuthServices/IOtpService.cs
namespace FuelDelivery.Application.Interfaces.IServices.IAuthServices
{
    public interface IOtpService
    {
        /// <summary>Returns (plainText, hash) pair.</summary>
        (string Plain, string Hash) GenerateOtp();

        bool VerifyOtp(string plain, string hash);
    }
}