// FuelDelivery.Domain/Entities/Role.cs
using Microsoft.AspNetCore.Identity;

namespace FuelDelivery.Domain.Entities
{
    /// <summary>Maps to fuel.roles. Extends IdentityRole<Guid>.</summary>
    public class Role : IdentityRole<Guid>
    {
        public string? Description { get; set; }
        public bool IsSystemRole { get; set; }
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}