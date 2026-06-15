using Microsoft.EntityFrameworkCore;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<User>> GetAllAsync()
        => await _db.users
            .Include(u => u.userRoles)
                .ThenInclude(ur => ur.role)
            .ToListAsync();

    public async Task<User?> GetByIdAsync(Guid id)
        => await _db.users
            .Include(u => u.userRoles)
                .ThenInclude(ur => ur.role)
            .FirstOrDefaultAsync(u => u.id == id);

    public async Task<User?> GetByUsernameAsync(string username)
        => await _db.users
            .Include(u => u.userRoles)
                .ThenInclude(ur => ur.role)
            .FirstOrDefaultAsync(u => u.username == username);

    public async Task AddAsync(User user)
    {
        _db.users.Add(user);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(User user)
    {
        _db.users.Update(user);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(User user)
    {
        _db.users.Remove(user);
        await _db.SaveChangesAsync();
    }
}
