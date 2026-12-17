using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRoleRepository : IUserRoleRepository
{
    private readonly AppDbContext _db;
    public UserRoleRepository(AppDbContext db)
    {
        _db = db;
    }
    public async Task<List<UserRole>> GetByUserIdAsync(Guid userId)
    {
        return await _db.UserRoles
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .ToListAsync();
    }
    public async Task<List<UserRole>> GetByRoleIdAsync(Guid roleId)
    {
        return await _db.UserRoles
            .AsNoTracking()
            .Where(x => x.RoleId == roleId)
            .ToListAsync();
    }
    public async Task<UserRole?> GetAsync(Guid userId, Guid roleId)
    {
        return await _db.UserRoles
            .FirstOrDefaultAsync(x => x.UserId == userId && x.RoleId == roleId);
    }
    public async Task AddAsync(UserRole userRole)
    {
        _db.UserRoles.Add(userRole);
        await _db.SaveChangesAsync();
    }
    public async Task DeleteAsync(UserRole userRole)
    {
        _db.UserRoles.Remove(userRole);
        await _db.SaveChangesAsync();
    }
}