namespace Application.Settings.Identity;

public class IdentityAppSettings : IIdentityAppSettings
{
    public bool SignInRequireConfirmedEmail { get; set; }
    public bool SigninRequireConfirmedPhoneNumber { get; set; }
    public bool UserRequireUniqueEmail { get; set; }
    public string UserAllowedUserNameCharacters { get; set; } = string.Empty;
    public bool LockoutAllowedForNewUsers { get; set; }
    public int LockoutDefaultLockoutTimeSpan { get; set; }
    public int LockoutMaxFailedAccessAttempts { get; set; }
    public int PasswordRequiredUniqueCharacters { get; set; }
    public bool PasswordRequireNonAlphanumericCharacters { get; set; }
    public bool PasswordRequireUppercase { get; set; }
    public bool PasswordRequireLowercase { get; set; }
    public int PasswordRequiredLength { get; set; }
    public bool PasswordRequireDigit { get; set; }
    public string CallbackUrl { get; set; } = string.Empty;
    public string FrontEndConfirmAccountUrl { get; set; } = string.Empty;
}
