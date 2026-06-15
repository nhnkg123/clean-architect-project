public class RoleService
{
    private readonly IRoleRepository _roleRepo;
    private readonly IPermissionRepository _permRepo;

    public RoleService(IRoleRepository roleRepo, IPermissionRepository permRepo)
    {
        _roleRepo = roleRepo;
        _permRepo = permRepo;
    }

    public Task<List<Role>> GetAllAsync() => _roleRepo.GetAllAsync();

    public Task<Role?> GetByIdAsync(Guid id) => _roleRepo.GetByIdAsync(id);

    public async Task CreateAsync(Role role)
    {
        role.id = Guid.NewGuid();
        await _roleRepo.AddAsync(role);
    }

    public Task UpdateAsync(Role role) => _roleRepo.UpdateAsync(role);

    public Task DeleteAsync(Role role) => _roleRepo.DeleteAsync(role);

    public async Task AssignPermissionAsync(Guid roleId, Guid permissionId)
    {
        var role = await _roleRepo.GetByIdAsync(roleId);
        var permission = await _permRepo.GetByIdAsync(permissionId);
        if (role == null || permission == null) return;

        role.rolePermissions.Add(new RolePermission { roleId = roleId, permissionId = permissionId, role = role, permission = permission });
        await _roleRepo.UpdateAsync(role);
    }
}
