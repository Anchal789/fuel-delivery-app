using Dapper;
using FuelDelivery.Application.Interfaces.IRepositories;
using FuelDelivery.Domain.Entities;
using FuelDelivery.Infrastructure.Data;

namespace FuelDelivery.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IConnectionFactory _factory;

    public UserRepository(IConnectionFactory factory)
        => _factory = factory;

    // ==========================================================
    // GET BY EMAIL (Normalized)
    // ==========================================================
    public async Task<ApplicationUser?> GetByEmailAsync(string email)
    {
        const string sql = """
            SELECT * FROM fuel.users
            WHERE normalized_email = @Email
              AND deleted_at IS NULL
            """;

        using var conn = _factory.CreateConnection();

        return await conn.QueryFirstOrDefaultAsync<ApplicationUser>(
            sql,
            new { Email = email.ToUpperInvariant() });
    }

    // ==========================================================
    // GET BY USERNAME (Normalized)
    // ==========================================================
    public async Task<ApplicationUser?> GetByUsernameAsync(string username)
    {
        const string sql = """
            SELECT * FROM fuel.users
            WHERE normalized_user_name = @UserName
              AND deleted_at IS NULL
            """;

        using var conn = _factory.CreateConnection();

        return await conn.QueryFirstOrDefaultAsync<ApplicationUser>(
            sql,
            new { UserName = username.ToUpperInvariant() });
    }

    // ==========================================================
    // GET BY ID
    // ==========================================================
    public async Task<ApplicationUser?> GetByIdAsync(Guid id)
    {
        const string sql = """
            SELECT * FROM fuel.users
            WHERE id = @Id
              AND deleted_at IS NULL
            """;

        using var conn = _factory.CreateConnection();

        return await conn.QueryFirstOrDefaultAsync<ApplicationUser>(
            sql,
            new { Id = id });
    }

    // ==========================================================
    // INSERT USER
    // ==========================================================
    public async Task AddAsync(ApplicationUser user)
    {
        const string sql = """
            INSERT INTO fuel.users
            (
                id,
                user_name,
                normalized_user_name,
                email,
                normalized_email,
                password_hash,
                email_confirmed,
                is_active,
                created_at
            )
            VALUES
            (
                @Id,
                @UserName,
                @NormalizedUserName,
                @Email,
                @NormalizedEmail,
                @PasswordHash,
                @EmailConfirmed,
                @IsActive,
                @CreatedAt
            )
            """;

        using var conn = _factory.CreateConnection();

        await conn.ExecuteAsync(sql, new
        {
            user.Id,
            user.UserName,
            NormalizedUserName = user.UserName.ToUpperInvariant(),
            user.Email,
            NormalizedEmail = user.Email!.ToUpperInvariant(),
            user.PasswordHash,
            user.EmailConfirmed,
            user.IsActive,
            user.CreatedAt
        });
    }

    // ==========================================================
    // UPDATE USER
    // ==========================================================
    public async Task UpdateAsync(ApplicationUser user)
    {
        const string sql = """
            UPDATE fuel.users SET
                email_confirmed = @EmailConfirmed,
                is_active = @IsActive,
                updated_at = @UpdatedAt,
                access_failed_count = @AccessFailedCount,
                lockout_end = @LockoutEnd
            WHERE id = @Id
            """;

        using var conn = _factory.CreateConnection();
        await conn.ExecuteAsync(sql, user);
    }

    // ==========================================================
    // GET ROLES (Custom Schema)
    // ==========================================================
    public async Task<IList<string>> GetRolesAsync(Guid userId)
    {
        const string sql = """
            SELECT r.name
            FROM fuel.roles r
            INNER JOIN fuel.user_roles ur ON ur.role_id = r.id
            WHERE ur.user_id = @UserId
            """;

        using var conn = _factory.CreateConnection();

        var roles = await conn.QueryAsync<string>(sql, new { UserId = userId });

        return roles.ToList();
    }
}