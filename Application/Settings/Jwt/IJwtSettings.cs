namespace Application.Settings.Jwt;

public interface IJwtSettings
{
    string JwtSigningKey { get; }
    bool ValidateIssuer { get; }
    bool ValidateAudience { get; }
    bool ValidateLifetime { get; }
    bool ValidateIssuerSigningKey { get; }
    string Issuer { get; }
    string Audience { get; }
    bool RequireAudience { get; }
    bool RequireExpirationTime { get; }
    bool RequireSignedTokens { get; }
    bool RefreshBeforeValidation { get; }
    int AccessTokenExpiryMinutes { get; }
}
