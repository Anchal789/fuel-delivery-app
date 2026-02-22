// FuelDelivery.Domain/Entities/OtpVerification.cs
namespace FuelDelivery.Domain.Entities
{
    /// <summary>
    /// Maps to fuel.otp_verifications.
    /// DB column: otp_hash (not hashed_otp).
    /// Auto-invalidates at 3 attempts via DB trigger.
    /// </summary>
    public class OtpVerification
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string OtpHash { get; private set; } = default!;   // DB: otp_hash
        public string Purpose { get; private set; } = "email_verification";
        public bool IsUsed { get; private set; }
        public int AttemptCount { get; private set; }
        public string? IpAddress { get; private set; }
        public DateTimeOffset IssuedAt { get; private set; }
        public DateTimeOffset ExpiresAt { get; private set; }
        public DateTimeOffset? UsedAt { get; private set; }

        // Required for Dapper materialization
        private OtpVerification() { }

        public static OtpVerification Create(
            Guid userId,
            string otpHash,
            string? ipAddress = null,
            string purpose = "email_verification")
        {
            return new OtpVerification
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                OtpHash = otpHash,
                Purpose = purpose,
                ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(5),
                IssuedAt = DateTimeOffset.UtcNow,
                IsUsed = false,
                AttemptCount = 0,
                IpAddress = ipAddress
            };
        }

        public void MarkUsed()
        {
            IsUsed = true;
            UsedAt = DateTimeOffset.UtcNow;
        }

        public void IncrementAttempt() => AttemptCount++;

        // Add inside OtpVerification class — repository reconstruction only
        public static OtpVerification Rehydrate(
            Guid id, Guid userId, string otpHash, string purpose,
            bool isUsed, int attemptCount, string? ipAddress,
            DateTimeOffset issuedAt, DateTimeOffset expiresAt, DateTimeOffset? usedAt)
        {
            return new OtpVerification
            {
                Id = id,
                UserId = userId,
                OtpHash = otpHash,
                Purpose = purpose,
                IsUsed = isUsed,
                AttemptCount = attemptCount,
                IpAddress = ipAddress,
                IssuedAt = issuedAt,
                ExpiresAt = expiresAt,
                UsedAt = usedAt
            };
        }
    }
}