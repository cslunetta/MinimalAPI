namespace MinimalAPI.Demo;

public static class DemoAuthEndpoints
{
    /// <summary>
    /// Registers the demo token endpoint. This endpoint simulates an identity provider for local development only.
    /// In production, tokens are issued by a third-party provider such as Entra ID and this endpoint does not exist.
    /// </summary>
    public static void MapDemoAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/auth").WithTags("Demo Auth");

        group.MapPost("/token", (AuthRequest request, IDemoTokenService tokenService) =>
        {
            var response = tokenService.GenerateToken(request);
            return response is not null ? Results.Ok(response) : Results.Unauthorized();
        })
        .WithName("GetDemoToken")
        .WithSummary("Generate a demo JWT token")
        .WithDescription("Demo only — simulates an identity provider. In production this endpoint does not exist; tokens are issued by Entra ID or equivalent.")
        .Produces<AuthResponse>(200)
        .Produces(401)
        .AllowAnonymous();
    }
}
