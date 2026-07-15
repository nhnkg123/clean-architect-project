using Domain.Entities;

namespace Application.DTOs.Auth;

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public User User { get; set; } = new User();
}