using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MindSpark.Api.Models;
using MindSpark.Shared.Data;
using MindSpark.Shared.Models;

namespace MindSpark.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly SymmetricSecurityKey _key;

    public AuthController(AppDbContext db, SymmetricSecurityKey key)
    {
        _db = db;
        _key = key;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        if (await _db.Users.AnyAsync(u => u.Username == req.Username))
            return BadRequest("Username already taken");
        if (await _db.Users.AnyAsync(u => u.Email == req.Email))
            return BadRequest("Email already taken");

        var role = req.Role switch
        {
            "Teacher" => UserRole.Teacher,
            "Admin" => UserRole.Admin,
            _ => UserRole.Student
        };
        TeacherType? tt = req.TeacherType switch
        {
            "PGT" => TeacherType.PGT,
            "TGT" => TeacherType.TGT,
            _ => null
        };

        var user = new User
        {
            Username = req.Username,
            Email = req.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
            FullName = req.FullName,
            Role = role,
            TeacherType = tt,
            Grade = req.Grade
        };
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new AuthResponse(GenerateToken(user), MapUser(user)));
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == req.Username);
        if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return Unauthorized("Invalid username or password");

        return Ok(new AuthResponse(GenerateToken(user), MapUser(user)));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _db.Users.FindAsync(userId);
        if (user == null) return NotFound();
        return Ok(MapUser(user));
    }

    private string GenerateToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };
        var creds = new SigningCredentials(_key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static UserDto MapUser(User u) => new(
        u.Id, u.Username, u.Email, u.FullName,
        u.Role.ToString(), u.TeacherType?.ToString(), u.Grade,
        u.Points, u.CreatedAt);
}
