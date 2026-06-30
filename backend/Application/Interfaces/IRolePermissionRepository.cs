using Domain.Entities;
namespace Application.Interfaces;

public interface IRolePermissionRepository
{
    Task<List<RolePermission>> GetByRoleIdAsync(Guid roleId);
    Task<List<RolePermission>> GetByPermissionIdAsync(Guid permissionId);
    Task<RolePermission?> GetAsync(Guid roleId, Guid permissionId);
    Task AddAsync(RolePermission rolePermission);
    Task DeleteAsync(RolePermission rolePermission);
}