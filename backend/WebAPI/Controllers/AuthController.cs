using Microsoft.AspNetCore.Mvc;

public class RegisterRequest { public string username { get; set; } = ""; public string email { get; set; } = ""; public string password { get; set; } = ""; }
public class LoginRequest { public string username { get; set; } = ""; public string password { get; set; } = ""; }

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    private readonly IUserRepository _userRepo;

    public AuthController(AuthService auth, IUserRepository userRepo)
    {
        _auth = auth;
        _userRepo = userRepo;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        var exists = await _userRepo.GetByUsernameAsync(req.username);
        if (exists != null) return Conflict(new { message = "username_taken" });

        var user = await _auth.RegisterAsync(req.username, req.email, req.password);
        return Ok(new { id = user.id, username = user.username, email = user.email });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var token = await _auth.AuthenticateAsync(req.username, req.password);
        if (token == null) return Unauthorized();
        return Ok(new { token });
    }
}
