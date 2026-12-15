
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Property.Application.Contract.Identity;
using Property.Application.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Property.Identity.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtSetting _jwt;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        IOptions<JwtSetting> jwtSettings)
    {
        _userManager = userManager;
        _jwt = jwtSettings.Value;
    }

    public async Task<LoginResponse> Login(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
            throw new UnauthorizedAccessException("Invalid email or password.");

        var isPasswordValid = await _userManager.CheckPasswordAsync(
            user, request.Password);

        if (!isPasswordValid)
            throw new UnauthorizedAccessException("Invalid email or password.");

        var isAdmin = await _userManager.IsInRoleAsync(user, "Admin");

        if (!isAdmin)
            throw new UnauthorizedAccessException("Access denied. Admin only.");

        return await CreateResponse(user);
    }

    private async Task<LoginResponse> CreateResponse(ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var token = GenerateToken(user, roles);

        return new LoginResponse
        {
            UserId = user.Id,
            Name = user.Name ?? "",
            Email = user.Email,
            Role = "Admin",
            Token = new JwtSecurityTokenHandler().WriteToken(token)
        };
    }

    private JwtSecurityToken GenerateToken(
        ApplicationUser user,
        IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email!)
        };

        claims.AddRange(
            roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwt.Key));

        return new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.DurationInMinutes),
            signingCredentials: new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256));
    }
}
