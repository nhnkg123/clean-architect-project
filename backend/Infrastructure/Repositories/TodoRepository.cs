using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class TodoRepository : ITodoRepository
{
    private readonly AppDbContext _db;

    public TodoRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<List<Todo>> GetAllAsync()
        => await _db.todo.ToListAsync();

    public async Task AddAsync(Todo todo)
    {
        _db.todo.Add(todo);
        await _db.SaveChangesAsync();
    }
}