using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class RolePermissionRepository : IRolePermissionRepository
{
    private readonly AppDbContext _db;

    public RolePermissionRepository(AppDbContext db)
    {
        _db = db;
    }
    public async Task<List<RolePermission>> GetByRoleIdAsync(Guid roleId)
    {
        return await _db.RolePermissions
            .AsNoTracking()
            .Where(x => x.RoleId == roleId)
            .ToListAsync();
    }
    public async Task<List<RolePermission>> GetByPermissionIdAsync(Guid permissionId)
    {
        return await _db.RolePermissions
            .AsNoTracking()
            .Where(x => x.PermissionId == permissionId)
            .ToListAsync();
    }
    public async Task<RolePermission?> GetAsync(Guid roleId, Guid permissionId)
    {
        return await _db.RolePermissions
            .FirstOrDefaultAsync(x => x.RoleId == roleId && x.PermissionId == permissionId);
    }
    public async Task AddAsync(RolePermission rolePermission)
    {
        _db.RolePermissions.Add(rolePermission);
        await _db.SaveChangesAsync();
    }
    public async Task DeleteAsync(RolePermission rolePermission)
    {
        _db.RolePermissions.Remove(rolePermission);
        await _db.SaveChangesAsync();
    }
}