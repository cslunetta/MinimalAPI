namespace MinimalAPI.Demo;

public record AuthResponse(string Token, string Role, DateTime ExpiresAt);
