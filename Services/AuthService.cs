using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Web_API_for_Contacts_2._0.Data;
using Web_API_for_Contacts_2._0.Dtos;
using Web_API_for_Contacts_2._0.Models;

namespace Web_API_for_Contacts_2._0.Services;

public class AuthService(ContactsDbContext db, IConfiguration configuration) : IAuthService
{
    private readonly ContactsDbContext _db = db;
    private readonly IConfiguration _configuration = configuration;
    private readonly PasswordHasher<AppUser> _passwordHasher = new();

    public async Task<(AuthResponseDto? Response, string? ErrorMessage)> RegisterAsync(
        RegisterDto input,
        CancellationToken ct = default)
    {
        var normalizedEmail = input.Email.Trim().ToLowerInvariant();

        var exists = await _db.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail, ct);
        if (exists)
            return (null, $"User with email '{normalizedEmail}' already exists.");

        var user = new AppUser
        {
            Email = normalizedEmail,
            Role = "User"
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, input.Password);

        await _db.Users.AddAsync(user, ct);
        await _db.SaveChangesAsync(ct);

        return (GenerateAuthResponse(user), null);
    }

    public async Task<AuthResponseDto?> LoginAsync(
        LoginDto input,
        CancellationToken ct = default)
    {
        var normalizedEmail = input.Email.Trim().ToLowerInvariant();

        var user = await _db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail, ct);

        if (user is null)
            return null;

        var verificationResult = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, input.Password);
        if (verificationResult == PasswordVerificationResult.Failed)
            return null;

        return GenerateAuthResponse(user);
    }

    private AuthResponseDto GenerateAuthResponse(AppUser user)
    {
        var jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT Key is not configured.");
        var issuer = _configuration["Jwt:Issuer"] ?? "ContactsApi";
        var audience = _configuration["Jwt:Audience"] ?? "ContactsApiUsers";
        var expiryMinutes = int.TryParse(_configuration["Jwt:ExpiryMinutes"], out var mins) ? mins : 60;

        var expiresAtUtc = DateTime.UtcNow.AddMinutes(expiryMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return new AuthResponseDto
        {
            Token = tokenString,
            Email = user.Email,
            Role = user.Role,
            ExpiresAtUtc = expiresAtUtc
        };
    }
}
