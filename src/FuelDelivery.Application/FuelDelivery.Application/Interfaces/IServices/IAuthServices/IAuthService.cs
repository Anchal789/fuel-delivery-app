using FuelDelivery.Application.Common;
using FuelDelivery.Application.DTOs.Auth;

namespace FuelDelivery.Application.Interfaces.IServices.IAuthServices
{
    public interface IAuthService
    {
        Task<ResponseModel> RegisterAsync(RegisterRequest request);
        Task<ResponseModel> VerifyOtpAsync(VerifyOtpRequest request);
        Task<ResponseModel<AuthResponse>> LoginAsync(LoginRequest request, string ipAddress, string userAgent);
        Task<ResponseModel<AuthResponse>> RefreshTokenAsync(RefreshTokenRequest request, string ipAddress, string userAgent);
        Task<ResponseModel> LogoutAsync(string refreshToken);
    }
}
