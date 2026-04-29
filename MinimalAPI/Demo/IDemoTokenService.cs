namespace MinimalAPI.Demo;

public interface IDemoTokenService
{
    /// <summary>Validates credentials against the demo user store and returns a JWT, or null if credentials are invalid.</summary>
    AuthResponse? GenerateToken(AuthRequest request);
}
