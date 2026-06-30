using Application.DTOs.Users;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class UserService
{
    private readonly IUserRepository _userRepo;
    private readonly IRoleRepository _roleRepo;
    private readonly IUserRoleRepository _userRoleRepo;

    public UserService(
        IUserRepository userRepo,
        IRoleRepository roleRepo,
        IUserRoleRepository userRoleRepo)
    {
        _userRepo = userRepo;
        _roleRepo = roleRepo;
        _userRoleRepo = userRoleRepo;
    }
    public async Task<List<UserResponse>> GetAllAsync()
    {
        var users = await _userRepo.GetAllAsync();
        var result = new List<UserResponse>();
        foreach (var user in users)
        {
            var response = await BuildUserResponseAsync(user);
            result.Add(response);
        }
        return result;
    }
    public async Task<UserResponse?> GetByIdAsync(Guid id)
    {
        var user = await _userRepo.GetByIdAsync(id);
        if (user == null)
        {
            return null;
        }
        return await BuildUserResponseAsync(user);
    }

    public async Task AssignRoleAsync(Guid userId, Guid roleId)
    {
        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null)
        {
            throw new InvalidOperationException("user_not_found");
        }

        var role = await _roleRepo.GetByIdAsync(roleId);
        if (role == null)
        {
            throw new InvalidOperationException("role_not_found");
        }

        var existing = await _userRoleRepo.GetAsync(userId, roleId);
        if (existing != null)
        {
            return;
        }

        var userRole = new UserRole
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            RoleId = roleId
        };

        await _userRoleRepo.AddAsync(userRole);
    }
    public async Task RemoveRoleAsync(Guid userId, Guid roleId)
    {
        var existing = await _userRoleRepo.GetAsync(userId, roleId);
        if (existing == null)
        {
            return;
        }
        await _userRoleRepo.DeleteAsync(existing);
    }

    private async Task<UserResponse> BuildUserResponseAsync(User user)
    {
        var userRoles = await _userRoleRepo.GetByUserIdAsync(user.Id);
        var roleIds = userRoles.Select(x => x.RoleId).ToList();

        var roles = roleIds.Any()
            ? await _roleRepo.GetByIdsAsync(roleIds)
            : new List<Role>();

        return new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Roles = roles.Select(x => x.Name).ToList()
        };
    }
}