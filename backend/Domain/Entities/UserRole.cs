public class UserRole
{
    public Guid userId { get; set; }
    public User user { get; set; } = null!;
    public Guid roleId { get; set; }
    public Role role { get; set; } = null!;
}
