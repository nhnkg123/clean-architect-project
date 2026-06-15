public class User
{
    public Guid id { get; set; }
    public string username { get; set; } = "";
    public string email { get; set; } = "";
    public string passwordHash { get; set; } = "";
    public List<UserRole> userRoles { get; set; } = new();
}
