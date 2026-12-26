using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RMS.Application.DTOs.Auth;
using RMS.Application.Interfaces;
using RMS.Application.Interfaces.RMS.Application.Interfaces;
using RMS.Domain.Entities;
using RMS.Infrastructure.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace RMS.Infrastructure.Identity;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _context;
    public AuthService(UserManager<ApplicationUser> userManager,SignInManager<ApplicationUser> signInManager,
                                             IConfiguration configuration, ApplicationDbContext context)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _context = context;
    }

    // REGISTER
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (request.Password != request.ConfirmPassword)
            throw new ArgumentException("Passwords do not match.");

        var email = request.Email.Trim();

        var existingUser = await _userManager.FindByEmailAsync(email);

        if (existingUser != null)
            throw new InvalidOperationException("Email already registered.");

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim()
        };

        // Step 1: Create Identity user
        var result = await _userManager.CreateAsync(
            user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ",
                result.Errors.Select(e => e.Description));

            throw new ArgumentException(errors);
        }

        // Step 2: Assign Candidate role
        var roleResult = await _userManager.AddToRoleAsync(
            user, "Candidate");

        if (!roleResult.Succeeded)
            throw new InvalidOperationException(
                "Failed to assign Candidate role.");

        // Step 3: Create Candidate profile
        var candidate = new Candidate
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            FirstName = user.FirstName ?? string.Empty,
            LastName = user.LastName ?? string.Empty,
            Email = email,
            ExperienceYears = 0
        };

        _context.Candidates.Add(candidate);

        await _context.SaveChangesAsync();

        // Step 4: Commit both records
        await transaction.CommitAsync();

        // Step 5: Generate JWT
        return await GenerateJwtTokenAsync(user);
    }

    // LOGIN
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(
            request.Email.Trim());

        if (user == null)
            throw new UnauthorizedAccessException(
                "Invalid email or password.");

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true);

        if (!result.Succeeded)
            throw new UnauthorizedAccessException(
                "Invalid email or password.");

        return await GenerateJwtTokenAsync(user);
    }

    // JWT GENERATION
    private async Task<AuthResponse> GenerateJwtTokenAsync(
        ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var jwtSettings = _configuration.GetSection("Jwt");

        var issuer = jwtSettings["Issuer"]
            ?? throw new InvalidOperationException("JWT issuer missing.");

        var audience = jwtSettings["Audience"]
            ?? throw new InvalidOperationException("JWT audience missing.");

        var signingKey = jwtSettings["SigningKey"]
            ?? throw new InvalidOperationException("JWT signing key missing.");

        if (Encoding.UTF8.GetByteCount(signingKey) < 32)
            throw new InvalidOperationException(
                "JWT signing key must be at least 32 bytes.");

        if (!int.TryParse(jwtSettings["ExpiryMinutes"], out var minutes)
            || minutes <= 0)
        {
            throw new InvalidOperationException(
                "Invalid JWT expiry configuration.");
        }

        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(minutes);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email ?? string.Empty)
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(signingKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        var tokenString = new JwtSecurityTokenHandler()
            .WriteToken(token);

        return new AuthResponse
        {
            AccessToken = tokenString,
            ExpiresAt = expiresAt,
            Email = user.Email ?? string.Empty,
            Role = roles.FirstOrDefault() ?? string.Empty
        };
    }
}