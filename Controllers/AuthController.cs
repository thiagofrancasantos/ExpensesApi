using Expenses.API.Data;
using Expenses.API.Dtos;
using Expenses.API.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Expenses.API.Controllers;
[Route("api/[controller]")]
[ApiController]
[EnableCors("AllowAll")]
public class AuthController(AppDbContext context, PasswordHasher<User> passwordHasher) : ControllerBase
{
    [HttpPost("Login")]
    public IActionResult Login([FromBody] LoginUserDto payload)
    {
        var user = context.Users.FirstOrDefault(n => n.Email == payload.Email);

        if(user == null)
        {
            return Unauthorized("Invalid Credentials");
        }

        var result = passwordHasher.VerifyHashedPassword(user, user.Password, payload.PassWord);
        if(result == PasswordVerificationResult.Failed)
        {
            return Unauthorized("Invalid credentials");
        }

        var token = GenerateJwtToken(user);
        return Ok(new { Token = token });
    }


    [HttpPost("Register")]
    public IActionResult Register([FromBody] PostUserDto payload)
    {
        if (context.Users.Any(n => n.Email == payload.Email))
            return BadRequest("This email address isa already taken");

        var hashedPassword = passwordHasher.HashPassword(null, payload.PassWord);

        var newUser = new User()
        {
            Email = payload.Email,
            Password = hashedPassword,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };

        context.Users.Add(newUser);
        context.SaveChanges();

        var token = GenerateJwtToken(newUser);


        return Ok(new { Token = token });
    }

    private string GenerateJwtToken(User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your-very-secure-secret-key-32-chars-long"));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: "dotnetshow.net",
            audience: "dotnetshow.net",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }


    //builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    //.AddJwtBearer(options =>
    //{
    //    options.TokenValidationParameters = new TokenValidationParameters
    //    {
    //        ValidateIssuer = true,
    //        ValidateAudience = true,
    //        ValidateLifetime = true,
    //        ValidateIssuerSigningKey = true,

    //        ValidIssuer = "dotnetshow.net",
    //        ValidAudience = "dotnetshow.net",
    //        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your-very-secure-secret-key-32-chars-long"))
    //    };
    //});
}
