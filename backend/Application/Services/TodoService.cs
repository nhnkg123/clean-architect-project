public class TodoService
{
    private readonly ITodoRepository _repo;
    public TodoService(ITodoRepository repo)
    {
        _repo = repo;
    }
    public Task<List<Todo>> GetAll() => _repo.GetAllAsync();
    public Task Add(string title)
    {
        return _repo.AddAsync(
            new Todo()
            {
                id = Guid.NewGuid(),
                title = title
            });
    }
}