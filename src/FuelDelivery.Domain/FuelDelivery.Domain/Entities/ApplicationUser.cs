using Microsoft.AspNetCore.Identity;
namespace FuelDelivery.Domain.Entities
{
    /// <summary>
    /// Maps to fuel.users table.
    /// Extends IdentityUser with custom audit fields and soft-delete.
    /// No business logic here — pure data representation (SRP).
    /// </summary>
 
    public class ApplicationUser : IdentityUser<Guid>
    {
        // ----- Profile -----
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? AvatarUrl { get; set; }
        public DateOnly? DateOfBirth { get; set; }

        // ----- Account State -----
        public bool IsActive { get; set; } = true;

        // ----- Social Login -----
        public string? AuthProvider { get; set; }
        public string? ProviderSubject { get; set; }

        // ----- Audit -----
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? DeletedAt { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? UpdatedBy { get; set; }

        // ----- Navigation -----
        public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
        public ICollection<OtpVerification> OtpVerifications { get; set; } = [];
        public ICollection<UserRole> UserRoles { get; set; } = [];
    }
}
