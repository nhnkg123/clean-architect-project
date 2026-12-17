using Domain.Entities;
namespace Application.Interfaces;

public interface IUserRoleRepository
{
    Task<List<UserRole>> GetByUserIdAsync(Guid userId);
    Task<List<UserRole>> GetByRoleIdAsync(Guid roleId);
    Task<UserRole?> GetAsync(Guid userId, Guid roleId);
    Task AddAsync(UserRole userRole);
    Task DeleteAsync(UserRole userRole);
}