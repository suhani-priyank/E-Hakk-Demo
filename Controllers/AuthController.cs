using E_Hakk_Backend.Data;
using E_Hakk_Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace E_Hakk_Backend.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db) => _db = db;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
            return BadRequest(new { message = "FullName, Email and Password are required." });

        var email = request.Email.Trim().ToLowerInvariant();
        var existing = await _db.Users.FirstOrDefaultAsync(x => x.Email == email);
        if (existing != null)
            return BadRequest(new { message = "Email already registered" });

        var user = new User
        {
            FullName = request.FullName.Trim(),
            Email = email,
            Mobile = request.Mobile ?? "",
            Role = string.IsNullOrWhiteSpace(request.Role) ? "Citizen" : request.Role.Trim(),
            PasswordHash = HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { message = "Registration successful", user.Id, user.FullName, user.Email, user.Mobile, user.Role });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var email = request.Email?.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email);

        if (user == null || !VerifyPassword(request.Password ?? "", user.PasswordHash))
            return Unauthorized(new { message = "Invalid email or password" });

        return Ok(new { message = "Login successful", user.Id, user.FullName, user.Email, user.Mobile, user.Role });
    }

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    private static bool VerifyPassword(string password, string hash) =>
        HashPassword(password).Equals(hash, StringComparison.OrdinalIgnoreCase);
}

public class RegisterRequest
{
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Mobile { get; set; }
    public string? Role { get; set; }
    public string Password { get; set; } = "";
}

public class LoginRequest
{
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";
}
