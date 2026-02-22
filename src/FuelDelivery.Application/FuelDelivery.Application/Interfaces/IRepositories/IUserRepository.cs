using FuelDelivery.Domain.Entities;

namespace FuelDelivery.Application.Interfaces.IRepositories
{
    public interface IUserRepository
    {
        Task<ApplicationUser?> GetByEmailAsync(string email);
        Task AddAsync(ApplicationUser user);
        Task<ApplicationUser?> GetByUsernameAsync(string username);
        Task<ApplicationUser?> GetByIdAsync(Guid id);
        Task UpdateAsync(ApplicationUser user);
        Task<IList<string>> GetRolesAsync(Guid userId);
        //Task<IList<(Guid RoleId, string RoleName)>> GetRolesWithIdsAsync(Guid userId);
    }
}
