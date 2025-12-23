using Domain.Entities;
using System.Security.Claims;

namespace Application.Services.Token
{
    public interface ITokenService
    {
        string GenerateAccessToken(AppUser user, IEnumerable<string> roles);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
