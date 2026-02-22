// FuelDelivery.Application/Services/AuthServices/OtpService.cs
using FuelDelivery.Application.Interfaces.IServices.IAuthServices;
using System.Security.Cryptography;
using System.Text;

namespace FuelDelivery.Application.Services.AuthServices
{
    public class OtpService : IOtpService
    {
        public (string Plain, string Hash) GenerateOtp()
        {
            var plain = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
            return (plain, HashOtp(plain));
        }

        public bool VerifyOtp(string plain, string hash)
            => HashOtp(plain) == hash;

        private static string HashOtp(string otp)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(otp));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
    }
}