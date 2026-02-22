// FuelDelivery.Domain/Entities/RefreshToken.cs
namespace FuelDelivery.Domain.Entities
{
    /// <summary>
    /// Maps to fuel.refresh_tokens.
    /// DB column: token_hash (not hashed_token).
    /// </summary>
    public class RefreshToken
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string TokenHash { get; private set; } = default!;   // DB: token_hash
        public Guid Jti { get; private set; }                       // DB: jti (links to access token)
        public string? DeviceId { get; private set; }
        public string? IpAddress { get; private set; }
        public string? UserAgent { get; private set; }
        public DateTimeOffset IssuedAt { get; private set; }
        public DateTimeOffset ExpiresAt { get; private set; }
        public DateTimeOffset? RevokedAt { get; private set; }
        public string? RevokeReason { get; private set; }           // 'logout'|'replaced'|'admin'
        public Guid? ReplacedBy { get; private set; }
        public DateTimeOffset CreatedAt { get; private set; }

        // Navigation
        public ApplicationUser User { get; private set; } = default!;

        // Required for Dapper materialization
        private RefreshToken() { }

        public static RefreshToken Create(
            Guid userId,
            string tokenHash,
            DateTimeOffset expiresAt,
            Guid jti,
            string? deviceId = null,
            string? ipAddress = null,
            string? userAgent = null)
        {
            return new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                TokenHash = tokenHash,
                Jti = jti,
                ExpiresAt = expiresAt,
                IssuedAt = DateTimeOffset.UtcNow,
                CreatedAt = DateTimeOffset.UtcNow,
                DeviceId = deviceId,
                IpAddress = ipAddress,
                UserAgent = userAgent
            };
        }

        // Add inside RefreshToken class — repository reconstruction only
        public static RefreshToken Rehydrate(
            Guid id, Guid userId, string tokenHash, Guid jti,
            DateTimeOffset expiresAt, DateTimeOffset issuedAt,
            DateTimeOffset? revokedAt, string? revokeReason,
            string? deviceId, string? ipAddress, string? userAgent,
            DateTimeOffset createdAt, ApplicationUser user)
        {
            return new RefreshToken
            {
                Id = id,
                UserId = userId,
                TokenHash = tokenHash,
                Jti = jti,
                ExpiresAt = expiresAt,
                IssuedAt = issuedAt,
                RevokedAt = revokedAt,
                RevokeReason = revokeReason,
                DeviceId = deviceId,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                CreatedAt = createdAt,
                User = user
            };
        }

        public void Revoke(string reason = "logout")
        {
            RevokedAt = DateTimeOffset.UtcNow;
            RevokeReason = reason;
        }

        public void SetReplacedBy(Guid newTokenId) => ReplacedBy = newTokenId;

        public bool IsExpired => DateTimeOffset.UtcNow >= ExpiresAt;
        public bool IsRevoked => RevokedAt.HasValue;
        public bool IsActive => !IsRevoked && !IsExpired;
    }
}