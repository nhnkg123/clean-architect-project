using Microsoft.EntityFrameworkCore;

public class PermissionRepository : IPermissionRepository
{
    private readonly AppDbContext _db;

    public PermissionRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Permission>> GetAllAsync()
        => await _db.permissions
            .Include(p => p.rolePermissions)
                .ThenInclude(rp => rp.role)
            .ToListAsync();

    public async Task<Permission?> GetByIdAsync(Guid id)
        => await _db.permissions
            .Include(p => p.rolePermissions)
                .ThenInclude(rp => rp.role)
            .FirstOrDefaultAsync(p => p.id == id);

    public async Task<Permission?> GetByNameAsync(string name)
        => await _db.permissions
            .Include(p => p.rolePermissions)
                .ThenInclude(rp => rp.role)
            .FirstOrDefaultAsync(p => p.name == name);

    public async Task AddAsync(Permission permission)
    {
        _db.permissions.Add(permission);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Permission permission)
    {
        _db.permissions.Update(permission);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Permission permission)
    {
        _db.permissions.Remove(permission);
        await _db.SaveChangesAsync();
    }
}
