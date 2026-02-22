// FuelDelivery.Application/Interfaces/IRepositories/AuthRepositories/IRefreshTokenRepository.cs
using FuelDelivery.Domain.Entities;

namespace FuelDelivery.Application.Interfaces.IRepositories.AuthRepositories
{
    public interface IRefreshTokenRepository
    {
        Task AddAsync(RefreshToken token);
        Task<RefreshToken?> GetByTokenHashAsync(string tokenHash);
        Task RevokeAsync(Guid id, string reason = "logout");
        Task RevokeAllForUserAsync(Guid userId, string reason = "logout");
    }
}