using Application.DTOs.Permissions;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class PermissionService
{
    private readonly IPermissionRepository _permissionRepo;

    public PermissionService(IPermissionRepository permissionRepo)
    {
        _permissionRepo = permissionRepo;
    }

    public async Task<List<Permission>> GetAllAsync()
    {
        return await _permissionRepo.GetAllAsync();
    }

    public async Task<Permission?> GetByIdAsync(Guid id)
    {
        return await _permissionRepo.GetByIdAsync(id);
    }

    public async Task<Permission> CreateAsync(CreatePermissionRequest request)
    {
        var existing = await _permissionRepo.GetByNameAsync(request.Name);
        if (existing != null)
        {
            throw new InvalidOperationException("permission_name_already_exists");
        }

        var permission = new Permission
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description.Trim()
        };

        await _permissionRepo.AddAsync(permission);

        return permission;
    }
}