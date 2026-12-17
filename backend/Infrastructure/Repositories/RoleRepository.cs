using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly AppDbContext _db;
    public RoleRepository(AppDbContext db)
    {
        _db = db;
    }
    public async Task<List<Role>> GetAllAsync()
    {
        return await _db.Roles
            .AsNoTracking()
            .ToListAsync();
    }
    public async Task<Role?> GetByIdAsync(Guid id)
    {
        return await _db.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }
    public async Task<Role?> GetByNameAsync(string name)
    {
        return await _db.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == name);
    }
    public async Task<List<Role>> GetByIdsAsync(List<Guid> ids)
    {
        return await _db.Roles
            .AsNoTracking()
            .Where(x => ids.Contains(x.Id))
            .ToListAsync();
    }
    public async Task AddAsync(Role role)
    {
        _db.Roles.Add(role);
        await _db.SaveChangesAsync();
    }
    public async Task UpdateAsync(Role role)
    {
        role.UpdatedAtUtc = DateTime.UtcNow;
        _db.Roles.Update(role);
        await _db.SaveChangesAsync();
    }
    public async Task DeleteAsync(Role role)
    {
        _db.Roles.Remove(role);
        await _db.SaveChangesAsync();
    }
}