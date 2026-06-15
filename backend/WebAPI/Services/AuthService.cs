using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

public class AuthService
{
    private readonly IUserRepository _userRepo;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthService(IUserRepository userRepo, IConfiguration config)
    {
        _userRepo = userRepo;
        _config = config;
    }

    public async Task<User> RegisterAsync(string username, string email, string password)
    {
        var user = new User { id = Guid.NewGuid(), username = username, email = email };
        user.passwordHash = _hasher.HashPassword(user, password);
        await _userRepo.AddAsync(user);
        return user;
    }

    public async Task<string?> AuthenticateAsync(string username, string password)
    {
        var user = await _userRepo.GetByUsernameAsync(username);
        if (user == null) return null;

        var result = _hasher.VerifyHashedPassword(user, user.passwordHash, password);
        if (result == PasswordVerificationResult.Failed) return null;

        return GenerateJwtToken(user);
    }

    public string GenerateJwtToken(User user)
    {
        var key = _config["Jwt:Key"] ?? string.Empty;
        var issuer = _config["Jwt:Issuer"] ?? string.Empty;
        var audience = _config["Jwt:Audience"] ?? string.Empty;
        var expiresMinutes = int.TryParse(_config["Jwt:ExpiresMinutes"], out var m) ? m : 60;

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.username),
            new Claim(JwtRegisteredClaimNames.Email, user.email)
        };

        if (user.userRoles != null)
        {
            foreach (var ur in user.userRoles)
            {
                if (ur.role != null && !string.IsNullOrEmpty(ur.role.name))
                {
                    claims.Add(new Claim(ClaimTypes.Role, ur.role.name));
                }
            }
        }

        var keyBytes = Encoding.UTF8.GetBytes(key);
        var sym = new SymmetricSecurityKey(keyBytes);
        var creds = new SigningCredentials(sym, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
