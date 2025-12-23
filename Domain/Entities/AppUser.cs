using Microsoft.AspNetCore.Identity;

namespace Domain.Entities;

public class AppUser : IdentityUser
{
    public AppUser() { }

    public string FirstName { get; set; } = string.Empty;
    public string NormalizedFirstName { get; set;  } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string NormalizedLastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpiryTime { get; set; }
}
