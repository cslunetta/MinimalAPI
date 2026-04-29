using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MinimalAPI.Demo;

public class DemoTokenService(IConfiguration configuration) : IDemoTokenService
{
    private static readonly Dictionary<string, (string Password, string Role)> Users = new()
    {
        ["admin@mnps.org"]  = ("Admin1234!",  "Admin"),
        ["viewer@mnps.org"] = ("Viewer1234!", "Viewer")
    };

    /// <inheritdoc/>
    public AuthResponse? GenerateToken(AuthRequest request)
    {
        if (!Users.TryGetValue(request.Email, out var user) || user.Password != request.Password)
            return null;

        var jwt = configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
        var expiry = DateTime.UtcNow.AddHours(1);

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, request.Email),
                new Claim(JwtRegisteredClaimNames.Email, request.Email),
                new Claim(ClaimTypes.Role, user.Role)
            ],
            expires: expiry,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token), user.Role, expiry);
    }
}
