using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Clubs.Models;
using Clubs.Models.Dto;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Clubs.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly IValidator<RegisterDto> _validator;

    public AuthController(AppDbContext db, IConfiguration config, IValidator<RegisterDto> validator)
    {
        _db = db;
        _config = config;
        _validator = validator;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var check = await _validator.ValidateAsync(dto);
        if (!check.IsValid)
            return ValidationProblem(new ValidationProblemDetails(check.ToDictionary()));

        if (await _db.Users.AnyAsync(u => u.Username == dto.Username))
            return Problem("Цей логін вже зайнятий", statusCode: 409);

        var user = new User
        {
            Username = dto.Username,
            StudentName = dto.StudentName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        return Ok(new { token = CreateToken(user), studentName = user.StudentName });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Problem("Невірний логін або пароль", statusCode: 401);

        return Ok(new { token = CreateToken(user), studentName = user.StudentName });
    }

    private string CreateToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim("student_name", user.StudentName)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}