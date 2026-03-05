using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MyWebApiProject.Data;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using MyWebApiProject.Models;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.Users.SingleOrDefaultAsync(u => u.Username == request.Username);
        if (user == null || !VerifyPasswordHash(request.Password, user.PasswordHash, user.PasswordSalt))
        {
            return Unauthorized("Geçersiz kullanıcı adı veya şifre.");
        }

        var jwtSettings = _configuration.GetSection("JwtSettings");
        var token = GenerateJwtToken(user);
        var refreshToken = GenerateRefreshToken();

        // Refresh Token'ı kaydet
        // user.RefreshToken = refreshToken.Token;
        // user.RefreshTokenExpiryDate = refreshToken.ExpiryDate;

        _context.Users.Update(user);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            AccessToken = token,
            RefreshToken = refreshToken.Token,
            user.Id,
            user.Username,
            user.Email
        });
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest1 request)
    {
        // var user = await _context.Users.SingleOrDefaultAsync(u => u.RefreshToken == request.RefreshToken);
        // if (user == null || user.RefreshTokenExpiryDate <= DateTime.UtcNow)
        // {
        //     return Unauthorized("Geçersiz veya süresi dolmuş refresh token.");
        // }

        // var newAccessToken = GenerateJwtToken(user);
        // var newRefreshToken = GenerateRefreshToken();

        // // Yeni refresh token'ı kaydet
        // user.RefreshToken = newRefreshToken.Token;
        // user.RefreshTokenExpiryDate = newRefreshToken.ExpiryDate;

        // _context.Users.Update(user);
        // await _context.SaveChangesAsync();

        return Ok(new
        {
            //     AccessToken = newAccessToken,
            //     RefreshToken = newRefreshToken.Token
        });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (await _context.Users.AnyAsync(u => u.Username == request.Username || u.Email == request.Email))
        {
            return BadRequest("Kullanıcı adı veya e-posta zaten alınmış.");
        }

        CreatePasswordHash(request.Password, out byte[] passwordHash, out byte[] passwordSalt);

        var user = new UsersModels
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = passwordHash,
            PasswordSalt = passwordSalt
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(Register), new { id = user.Id }, "Kayıt başarılı!");
    }

    private string GenerateJwtToken(UsersModels user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"] ?? throw new InvalidOperationException("JWT Secret is not configured")));
        var credentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Role, "Admin")
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiryInMinutes"])),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private RefreshToken GenerateRefreshToken()
    {
        var randomBytes = new byte[32];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(randomBytes);
        }

        return new RefreshToken
        {
            Token = Convert.ToBase64String(randomBytes),
            ExpiryDate = DateTime.UtcNow.AddDays(7) // Refresh token süresi (örnek: 7 gün)
        };
    }

    private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
    {
        using var hmac = new HMACSHA256();
        passwordSalt = hmac.Key;
        passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
    }

    private bool VerifyPasswordHash(string password, byte[] storedHash, byte[] storedSalt)
    {
        using var hmac = new HMACSHA256(storedSalt);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
        return computedHash.SequenceEqual(storedHash);
    }
}

public class RefreshToken
{
    public required string Token { get; set; }
    public DateTime ExpiryDate { get; set; }
}

public class LoginRequest
{
    public required string Username { get; set; }
    public required string Password { get; set; }
}

public class RegisterRequest
{
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
}