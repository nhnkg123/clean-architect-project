public class Role
{
    public Guid id { get; set; }
    public string name { get; set; } = "";
    public string description { get; set; } = "";
    public List<UserRole> userRoles { get; set; } = new();
    public List<RolePermission> rolePermissions { get; set; } = new();
}
