using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class PermissionRepository : IPermissionRepository
{
    private readonly AppDbContext _db;
    public PermissionRepository(AppDbContext db)
    {
        _db = db;
    }
    public async Task<List<Permission>> GetAllAsync()
    {
        return await _db.Permissions
            .AsNoTracking()
            .ToListAsync();
    }
    public async Task<Permission?> GetByIdAsync(Guid id)
    {
        return await _db.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }
    public async Task<Permission?> GetByNameAsync(string name)
    {
        return await _db.Permissions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == name);
    }
    public async Task<List<Permission>> GetByIdsAsync(List<Guid> ids)
    {
        return await _db.Permissions
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ToListAsync();
    }
    public async Task AddAsync(Permission permission)
    {
        _db.Permissions.Add(permission);
        await _db.SaveChangesAsync();
    }
    public async Task UpdateAsync(Permission permission)
    {
        permission.UpdatedAtUtc = DateTime.UtcNow;
        _db.Permissions.Update(permission);
        await _db.SaveChangesAsync();
    }
    public async Task DeleteAsync(Permission permission)
    {
        _db.Permissions.Remove(permission);
        await _db.SaveChangesAsync();
    }
}
