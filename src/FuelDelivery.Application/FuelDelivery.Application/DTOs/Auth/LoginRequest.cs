namespace FuelDelivery.Application.DTOs.Auth
{
    public class LoginRequest
    {
        public string EmailOrUsername { get; set; } = string.Empty;  // was 'Identifier'
        public string Password { get; set; } = string.Empty;
        public string? DeviceId { get; set; }
    }
    public class SocialLoginRequest
    {
        public string Provider { get; set; } = default!; // Google | Microsoft
        public string IdToken { get; set; } = default!;
    }
}
