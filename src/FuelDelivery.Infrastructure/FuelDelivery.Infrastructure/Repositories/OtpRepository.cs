// FuelDelivery.Infrastructure/Repositories/AuthRepositories/OtpRepository.cs
using Dapper;
using FuelDelivery.Application.Interfaces.IRepositories.AuthRepositories;
using FuelDelivery.Domain.Entities;
using FuelDelivery.Infrastructure.Data;

namespace FuelDelivery.Infrastructure.Repositories.AuthRepositories
{
    public class OtpRepository : IOtpRepository
    {
        private readonly IConnectionFactory _factory;

        public OtpRepository(IConnectionFactory factory) => _factory = factory;

        public async Task AddAsync(OtpVerification otp)
        {
            // DB columns: otp_hash, issued_at, expires_at, attempt_count
            const string sql = """
    INSERT INTO fuel.otp_verifications
        (id, user_id, otp_hash, purpose, is_used, attempt_count,
         ip_address, issued_at, expires_at)
    VALUES
        (@Id, @UserId, @OtpHash, @Purpose, @IsUsed, @AttemptCount,
         @IpAddress::inet, @IssuedAt, @ExpiresAt)
    """;
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(sql, new
            {
                otp.Id,
                otp.UserId,
                otp.OtpHash,
                otp.Purpose,
                otp.IsUsed,
                otp.AttemptCount,
                otp.IpAddress,
                otp.IssuedAt,
                otp.ExpiresAt
            });
        }

        public async Task<OtpVerification?> GetLatestActiveAsync(
            Guid userId, string purpose = "email_verification")
        {
            const string sql = """
                SELECT id, user_id, otp_hash, purpose, is_used, attempt_count,
                       ip_address, issued_at, expires_at, used_at
                FROM fuel.otp_verifications
                WHERE user_id = @UserId
                  AND purpose = @Purpose
                  AND is_used = FALSE
                  AND expires_at > NOW()
                ORDER BY issued_at DESC
                LIMIT 1
                """;
            using var conn = _factory.CreateConnection();
            // Use dynamic to bypass private setters, then map via factory
            var row = await conn.QueryFirstOrDefaultAsync(sql, new { UserId = userId, Purpose = purpose });
            if (row is null) return null;

            return OtpVerification.Rehydrate(
                id: row.id,
                userId: row.user_id,
                otpHash: row.otp_hash,
                purpose: row.purpose,
                isUsed: row.is_used,
                attemptCount: (int)row.attempt_count,
                ipAddress: row.ip_address,
                issuedAt: row.issued_at,
                expiresAt: row.expires_at,
                usedAt: row.used_at);
        }

        public async Task MarkUsedAsync(Guid id)
        {
            const string sql = """
                UPDATE fuel.otp_verifications
                SET is_used = TRUE, used_at = NOW()
                WHERE id = @Id
                """;
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(sql, new { Id = id });
        }

        public async Task IncrementAttemptAsync(Guid id)
        {
            // DB trigger auto-invalidates at attempt_count >= 3
            const string sql = """
                UPDATE fuel.otp_verifications
                SET attempt_count = attempt_count + 1
                WHERE id = @Id
                """;
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(sql, new { Id = id });
        }


    }
}