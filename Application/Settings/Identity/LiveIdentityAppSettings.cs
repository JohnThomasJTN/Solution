using Microsoft.Extensions.Options;

namespace Application.Settings.Identity;

public class LiveIdentityAppSettings(IOptionsMonitor<IdentityAppSettings> monitor) : IIdentityAppSettings
{
    public bool SignInRequireConfirmedEmail => monitor.CurrentValue.SignInRequireConfirmedEmail;

    public bool SigninRequireConfirmedPhoneNumber => monitor.CurrentValue.SigninRequireConfirmedPhoneNumber;

    public bool UserRequireUniqueEmail => monitor.CurrentValue.UserRequireUniqueEmail;

    public string UserAllowedUserNameCharacters => monitor.CurrentValue.UserAllowedUserNameCharacters;

    public bool LockoutAllowedForNewUsers => monitor.CurrentValue.LockoutAllowedForNewUsers;

    public int LockoutDefaultLockoutTimeSpan => monitor.CurrentValue.LockoutDefaultLockoutTimeSpan;

    public int LockoutMaxFailedAccessAttempts => monitor.CurrentValue.LockoutMaxFailedAccessAttempts;

    public int PasswordRequiredUniqueCharacters => monitor.CurrentValue.PasswordRequiredUniqueCharacters;

    public bool PasswordRequireNonAlphanumericCharacters => monitor.CurrentValue.PasswordRequireNonAlphanumericCharacters;

    public bool PasswordRequireUppercase => monitor.CurrentValue.PasswordRequireUppercase;

    public bool PasswordRequireLowercase => monitor.CurrentValue.PasswordRequireLowercase;

    public int PasswordRequiredLength => monitor.CurrentValue.PasswordRequiredLength;

    public bool PasswordRequireDigit => monitor.CurrentValue.PasswordRequireDigit;

    public string CallbackUrl => monitor.CurrentValue.CallbackUrl;

    public string FrontEndConfirmAccountUrl => monitor.CurrentValue.FrontEndConfirmAccountUrl;
}
