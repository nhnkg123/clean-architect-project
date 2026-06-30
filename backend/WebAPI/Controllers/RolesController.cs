using Application.DTOs.Roles;
using Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/roles")]
[Authorize(Roles = "Admin")]
public class RolesController : ControllerBase
{
    private readonly RoleService _roleService;

    public RolesController(RoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var roles = await _roleService.GetAllAsync();
        return Ok(roles);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var role = await _roleService.GetByIdAsync(id);
        if (role == null)
        {
            return NotFound(new { message = "role_not_found" });
        }
        return Ok(role);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateRoleRequest request)
    {
        try
        {
            var role = await _roleService.CreateAsync(request);
            return Ok(role);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("{roleId}/permissions")]
    public async Task<IActionResult> AssignPermission(
        Guid roleId,
        [FromBody] AssignPermissionRequest request)
    {
        try
        {
            await _roleService.AssignPermissionAsync(roleId, request.PermissionId);
            return Ok(new { message = "permission_assigned" });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{roleId}/permissions/{permissionId}")]
    public async Task<IActionResult> RemovePermission(Guid roleId, Guid permissionId)
    {
        await _roleService.RemovePermissionAsync(roleId, permissionId);
        return Ok(new { message = "permission_removed" });
    }
}