// FuelDelivery.Infrastructure/Repositories/AuthRepositories/RefreshTokenRepository.cs
using Dapper;
using FuelDelivery.Application.Interfaces.IRepositories.AuthRepositories;
using FuelDelivery.Domain.Entities;
using FuelDelivery.Infrastructure.Data;

namespace FuelDelivery.Infrastructure.Repositories.AuthRepositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly IConnectionFactory _factory;

        public RefreshTokenRepository(IConnectionFactory factory) => _factory = factory;

        public async Task AddAsync(RefreshToken token)
        {
            // DB columns: token_hash, jti, revoked_at, revoke_reason, replaced_by, issued_at
            const string sql = """
    INSERT INTO fuel.refresh_tokens
        (id, user_id, token_hash, jti, device_id, ip_address, user_agent,
         issued_at, expires_at, created_at)
    VALUES
        (@Id, @UserId, @TokenHash, @Jti, @DeviceId,
         @IpAddress::inet,
         @UserAgent,
         @IssuedAt, @ExpiresAt, @CreatedAt)
    """;
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(sql, new
            {
                token.Id,
                token.UserId,
                token.TokenHash,
                token.Jti,
                token.DeviceId,
                token.IpAddress,
                token.UserAgent,
                token.IssuedAt,
                token.ExpiresAt,
                token.CreatedAt
            });
        }

        public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash)
        {
            // Join with users to populate navigation property
            const string sql = """
                SELECT rt.id, rt.user_id, rt.token_hash, rt.jti, rt.device_id,
                       rt.ip_address, rt.user_agent, rt.issued_at, rt.expires_at,
                       rt.revoked_at, rt.revoke_reason, rt.replaced_by, rt.created_at,
                       u.id, u.user_name, u.email, u.is_active, u.email_confirmed,
                       u.first_name, u.last_name
                FROM fuel.refresh_tokens rt
                INNER JOIN fuel.users u ON u.id = rt.user_id
                WHERE rt.token_hash = @TokenHash
                  AND rt.revoked_at IS NULL
                """;
            using var conn = _factory.CreateConnection();
            var results = await conn.QueryAsync<RefreshToken, ApplicationUser, RefreshToken>(
                sql,
                (rt, user) =>
                {
                    // Dapper maps public props; private-setter props need custom mapping
                    return MapRefreshToken(rt, user);
                },
                new { TokenHash = tokenHash },
                splitOn: "id"
            );
            return results.FirstOrDefault();
        }

        public async Task RevokeAsync(Guid id, string reason = "logout")
        {
            const string sql = """
                UPDATE fuel.refresh_tokens
                SET revoked_at = NOW(), revoke_reason = @Reason
                WHERE id = @Id
                """;
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(sql, new { Id = id, Reason = reason });
        }

        public async Task RevokeAllForUserAsync(Guid userId, string reason = "logout")
        {
            const string sql = """
                UPDATE fuel.refresh_tokens
                SET revoked_at = NOW(), revoke_reason = @Reason
                WHERE user_id = @UserId AND revoked_at IS NULL
                """;
            using var conn = _factory.CreateConnection();
            await conn.ExecuteAsync(sql, new { UserId = userId, Reason = reason });
        }

        // Since entity uses private setters, map manually from raw query result
        private static RefreshToken MapRefreshToken(RefreshToken rt, ApplicationUser user)
        {
            // Use reflection-based Dapper mapping for private setters, or use a DTO record
            // Simplest production approach: use internal constructor via Dapper's CustomTypeMap
            // For now, expose internal factory for repository use:
            return RefreshToken.Rehydrate(
                id: rt.Id,
                userId: rt.UserId,
                tokenHash: rt.TokenHash,
                jti: rt.Jti,
                expiresAt: rt.ExpiresAt,
                issuedAt: rt.IssuedAt,
                revokedAt: rt.RevokedAt,
                revokeReason: rt.RevokeReason,
                deviceId: rt.DeviceId,
                ipAddress: rt.IpAddress,
                userAgent: rt.UserAgent,
                createdAt: rt.CreatedAt,
                user: user);
        }
    }
}