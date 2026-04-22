public interface ITodoRepository
{
    Task<List<Todo>> GetAllAsync();
    Task AddAsync(Todo todo);
}