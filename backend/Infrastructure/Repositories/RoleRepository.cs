using Microsoft.EntityFrameworkCore;

public class RoleRepository : IRoleRepository
{
    private readonly AppDbContext _db;

    public RoleRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Role>> GetAllAsync()
        => await _db.roles
            .Include(r => r.rolePermissions)
                .ThenInclude(rp => rp.permission)
            .ToListAsync();

    public async Task<Role?> GetByIdAsync(Guid id)
        => await _db.roles
            .Include(r => r.rolePermissions)
                .ThenInclude(rp => rp.permission)
            .FirstOrDefaultAsync(r => r.id == id);

    public async Task<Role?> GetByNameAsync(string name)
        => await _db.roles
            .Include(r => r.rolePermissions)
                .ThenInclude(rp => rp.permission)
            .FirstOrDefaultAsync(r => r.name == name);

    public async Task AddAsync(Role role)
    {
        _db.roles.Add(role);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Role role)
    {
        _db.roles.Update(role);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Role role)
    {
        _db.roles.Remove(role);
        await _db.SaveChangesAsync();
    }
}
