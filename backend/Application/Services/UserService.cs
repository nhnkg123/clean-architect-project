public class UserService
{
    private readonly IUserRepository _userRepo;

    public UserService(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    public Task<List<User>> GetAllAsync() => _userRepo.GetAllAsync();

    public Task<User?> GetByIdAsync(Guid id) => _userRepo.GetByIdAsync(id);

    public async Task CreateAsync(User user)
    {
        user.id = Guid.NewGuid();
        await _userRepo.AddAsync(user);
    }

    public Task UpdateAsync(User user) => _userRepo.UpdateAsync(user);

    public Task DeleteAsync(User user) => _userRepo.DeleteAsync(user);
}
