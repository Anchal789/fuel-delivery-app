namespace FuelDelivery.Application.DTOs.Auth
{
    public class AuthResponse
    {
        public string AccessToken { get; set; } = default!;
        public string RefreshToken { get; set; } = default!;
        public DateTime ExpiresAt { get; set; }
        public UserInfoDto User { get; set; } = default!;
    }
}
