// FuelDelivery.Application/Interfaces/IRepositories/AuthRepositories/IOtpRepository.cs
using FuelDelivery.Domain.Entities;

namespace FuelDelivery.Application.Interfaces.IRepositories.AuthRepositories
{
    public interface IOtpRepository
    {
        Task AddAsync(OtpVerification otp);
        Task<OtpVerification?> GetLatestActiveAsync(Guid userId, string purpose = "email_verification");
        Task MarkUsedAsync(Guid id);
        Task IncrementAttemptAsync(Guid id);
    }
}