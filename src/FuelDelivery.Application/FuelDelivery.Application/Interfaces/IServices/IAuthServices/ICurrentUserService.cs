namespace FuelDelivery.Application.Interfaces.IServices.IAuthServices
{
    public interface ICurrentUserService
    {
        Guid? UserId { get; }
        string? Email { get; }
        bool IsAuthenticated { get; }
    }
}
