using Application.DTOs.Roles;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class RoleService
{
    private readonly IRoleRepository _roleRepo;
    private readonly IPermissionRepository _permissionRepo;
    private readonly IRolePermissionRepository _rolePermissionRepo;

    public RoleService(
        IRoleRepository roleRepo,
        IPermissionRepository permissionRepo,
        IRolePermissionRepository rolePermissionRepo)
    {
        _roleRepo = roleRepo;
        _permissionRepo = permissionRepo;
        _rolePermissionRepo = rolePermissionRepo;
    }
    public async Task<List<RoleResponse>> GetAllAsync()
    {
        var roles = await _roleRepo.GetAllAsync();
        var result = new List<RoleResponse>();
        foreach (var role in roles)
        {
            var response = await BuildRoleResponseAsync(role);
            result.Add(response);
        }
        return result;
    }
    public async Task<RoleResponse?> GetByIdAsync(Guid id)
    {
        var role = await _roleRepo.GetByIdAsync(id);
        if (role == null)
        {
            return null;
        }
        return await BuildRoleResponseAsync(role);
    }

    public async Task<Role> CreateAsync(CreateRoleRequest request)
    {
        var existing = await _roleRepo.GetByNameAsync(request.Name);
        if (existing != null)
        {
            throw new InvalidOperationException("role_name_already_exists");
        }
        var role = new Role
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description.Trim()
        };
        await _roleRepo.AddAsync(role);
        return role;
    }
    public async Task AssignPermissionAsync(Guid roleId, Guid permissionId)
    {
        var role = await _roleRepo.GetByIdAsync(roleId);
        if (role == null)
        {
            throw new InvalidOperationException("role_not_found");
        }

        var permission = await _permissionRepo.GetByIdAsync(permissionId);
        if (permission == null)
        {
            throw new InvalidOperationException("permission_not_found");
        }

        var existing = await _rolePermissionRepo.GetAsync(roleId, permissionId);
        if (existing != null)
        {
            return;
        }

        var rolePermission = new RolePermission
        {
            Id = Guid.NewGuid(),
            RoleId = roleId,
            PermissionId = permissionId
        };
        await _rolePermissionRepo.AddAsync(rolePermission);
    }

    public async Task RemovePermissionAsync(Guid roleId, Guid permissionId)
    {
        var existing = await _rolePermissionRepo.GetAsync(roleId, permissionId);
        if (existing == null)
        {
            return;
        }

        await _rolePermissionRepo.DeleteAsync(existing);
    }

    private async Task<RoleResponse> BuildRoleResponseAsync(Role role)
    {
        var rolePermissions = await _rolePermissionRepo.GetByRoleIdAsync(role.Id);
        var permissionIds = rolePermissions.Select(x => x.PermissionId).ToList();

        var permissions = permissionIds.Any()
            ? await _permissionRepo.GetByIdsAsync(permissionIds)
            : new List<Permission>();

        return new RoleResponse
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            Permissions = permissions.Select(x => x.Name).ToList()
        };
    }
}
