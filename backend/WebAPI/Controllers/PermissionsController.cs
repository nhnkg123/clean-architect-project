using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
// [Authorize(Roles = "Admin")]
public class PermissionsController : ControllerBase
{
    private readonly IPermissionRepository _permRepo;

    public PermissionsController(IPermissionRepository permRepo)
    {
        _permRepo = permRepo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var perms = await _permRepo.GetAllAsync();
        return Ok(perms);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Permission permission)
    {
        permission.id = Guid.NewGuid();
        await _permRepo.AddAsync(permission);
        return Ok(permission);
    }
}
