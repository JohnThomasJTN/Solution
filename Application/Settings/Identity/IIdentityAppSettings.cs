namespace Application.Settings.Identity;

public interface IIdentityAppSettings
{
    bool SignInRequireConfirmedEmail {get;}
    bool SigninRequireConfirmedPhoneNumber {get;}
    bool UserRequireUniqueEmail { get; }
    string UserAllowedUserNameCharacters { get; }
    bool LockoutAllowedForNewUsers { get; }
    int LockoutDefaultLockoutTimeSpan { get; }
    int LockoutMaxFailedAccessAttempts { get; }
    int PasswordRequiredUniqueCharacters { get; }
    bool PasswordRequireNonAlphanumericCharacters { get; }
    bool PasswordRequireUppercase { get; }
    bool PasswordRequireLowercase { get; }
    int PasswordRequiredLength { get; }
    bool PasswordRequireDigit { get; }
    string CallbackUrl { get; }
    string FrontEndConfirmAccountUrl { get; }
}
