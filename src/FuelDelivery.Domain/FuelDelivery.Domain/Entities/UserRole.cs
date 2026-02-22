// FuelDelivery.Domain/Entities/UserRole.cs
namespace FuelDelivery.Domain.Entities
{
    /// <summary>Maps to fuel.user_roles.</summary>
    public class UserRole
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public DateTimeOffset AssignedAt { get; set; } = DateTimeOffset.UtcNow;
        public Guid? AssignedBy { get; set; }

        // Navigation
        public ApplicationUser User { get; set; } = default!;
        public Role Role { get; set; } = default!;
    }
}