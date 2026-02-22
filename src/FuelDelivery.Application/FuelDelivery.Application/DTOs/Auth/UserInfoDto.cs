namespace FuelDelivery.Application.DTOs.Auth
{
    public class UserInfoDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public bool EmailConfirmed { get; set; }
        public bool IsActive { get; set; }
    }
}
