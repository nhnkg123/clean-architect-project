using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.DTOs.Auth;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Application.Services;

public class AuthService
{
    private readonly IUserRepository _userRepo;
    private readonly IUserRoleRepository _userRoleRepo;
    private readonly IRoleRepository _roleRepo;
    private readonly IConfiguration _config;
    private readonly PasswordHasher<User> _hasher = new();

    public AuthService(
        IUserRepository userRepo,
        IUserRoleRepository userRoleRepo,
        IRoleRepository roleRepo,
        IConfiguration config)
    {
        _userRepo = userRepo;
        _userRoleRepo = userRoleRepo;
        _roleRepo = roleRepo;
        _config = config;
    }

    public async Task<User> RegisterAsync(string username, string email, string password)
    {
        var existingUsername = await _userRepo.GetByUsernameAsync(username);
        if (existingUsername != null)
        {
            throw new InvalidOperationException("username_taken");
        }

        var existingEmail = await _userRepo.GetByEmailAsync(email);
        if (existingEmail != null)
        {
            throw new InvalidOperationException("email_taken");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username.Trim(),
            Email = email.Trim()
        };

        user.PasswordHash = _hasher.HashPassword(user, password);
        await _userRepo.AddAsync(user);

        return user;
    }

    public async Task<LoginResponse?> AuthenticateAsync(string username, string password)
    {
        var user = await _userRepo.GetByUsernameAsync(username);
        if (user == null)
        {
            return null;
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }
        var token = await GenerateJwtTokenAsync(user);

        return new LoginResponse
        {
            Token = token,
            User = user
        };
    }

    private async Task<string> GenerateJwtTokenAsync(User user)
    {
        var key = _config["Jwt:Key"] ?? string.Empty;
        var issuer = _config["Jwt:Issuer"] ?? string.Empty;
        var audience = _config["Jwt:Audience"] ?? string.Empty;
        var expiresMinutes = int.TryParse(_config["Jwt:ExpiresMinutes"], out var minutes)
            ? minutes
            : 60;

        if (string.IsNullOrWhiteSpace(key))
        {
            throw new InvalidOperationException("jwt_key_missing");
        }

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(JwtRegisteredClaimNames.Email, user.Email)
        };

        var userRoles = await _userRoleRepo.GetByUserIdAsync(user.Id);
        var roleIds = userRoles.Select(x => x.RoleId).ToList();

        if (roleIds.Any())
        {
            var roles = await _roleRepo.GetByIdsAsync(roleIds);

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.Name));
            }
        }

        var keyBytes = Encoding.UTF8.GetBytes(key);
        var securityKey = new SymmetricSecurityKey(keyBytes);
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}