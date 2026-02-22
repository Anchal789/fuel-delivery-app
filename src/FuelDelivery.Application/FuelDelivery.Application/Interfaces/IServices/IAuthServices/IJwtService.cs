// FuelDelivery.Application/Interfaces/IServices/IAuthServices/IJwtService.cs
using FuelDelivery.Domain.Entities;

namespace FuelDelivery.Application.Interfaces.IServices.IAuthServices
{
    public interface IJwtService
    {
        (string Token, Guid Jti) GenerateAccessToken(
            Guid userId,
            string email,
            IList<string> roles);

        (string Raw, string Hash, DateTimeOffset Expiry, Guid Jti)
            GenerateRefreshToken();

        string HashToken(string token);
    }
}