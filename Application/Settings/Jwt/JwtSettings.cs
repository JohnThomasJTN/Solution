namespace Application.Settings.Jwt;

public class JwtSettings : IJwtSettings
{
    public string JwtSigningKey { get; set; } = string.Empty;
    public bool ValidateIssuer { get; set; }
    public bool ValidateAudience { get; set; }
    public bool ValidateLifetime { get; set; }
    public bool ValidateIssuerSigningKey { get; set; }
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public bool RequireAudience { get; set; }
    public bool RequireExpirationTime { get; set; }
    public bool RequireSignedTokens { get; set; }
    public bool RefreshBeforeValidation { get; set; }
    public int AccessTokenExpiryMinutes { get; set; }
}
