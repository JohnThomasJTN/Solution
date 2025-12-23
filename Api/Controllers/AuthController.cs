using Application.Services.Email;
using Application.Services.Token;
using Application.Settings.Identity;
using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Persistance.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace Api.Controllers;

[Microsoft.AspNetCore.Mvc.Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly ILogger<AuthController> _logger;
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly IUserStore<AppUser> _userStore;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly AppDbContext _context;
    private readonly IEmailSenderService<AppUser> _email;
    private readonly IIdentityAppSettings _identitySettings;

    public AuthController(
        ILogger<AuthController> logger,
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        ITokenService tokenService,
        IUserStore<AppUser> userStore,
        RoleManager<IdentityRole> roleManager,
        AppDbContext context,
        IEmailSenderService<AppUser> email,
        IIdentityAppSettings identitySettings)
    {
        _logger = logger;
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _userStore = userStore;
        _roleManager = roleManager;
        _context = context;
        _email = email;
        _identitySettings = identitySettings;
    }

    [HttpPost("login")]
    public async Task<LoginResponseDto> LoginAsync(LoginDto request)
    {
        if (request is null || request.UserName is null || request.Password is null)
            return new LoginResponseDto(400, "Invalid Username or Password.");

        var user = await _userManager.FindByNameAsync(request.UserName);
        if (user == null)
            return new LoginResponseDto(400, "Invalid Username or Password.");
        if(!await _signInManager.CanSignInAsync(user))
        {
            return new LoginResponseDto(403, "Access Forbidden.");
        }

        if (!await _userManager.IsEmailConfirmedAsync(user))
        {
            return new LoginResponseDto(400, "Email Confirmation is Sill Needed.");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);

        if (!result.Succeeded)
        {
            await _userManager.AccessFailedAsync(user);
            return new LoginResponseDto(400, "Invalid Username or Password");
        }
        else if (result.IsLockedOut || result.IsNotAllowed)
        {
            await _userManager.AccessFailedAsync(user);
            return new LoginResponseDto(403, "Access Forbidden.");
        }

        var roles = await _userManager.GetRolesAsync(user);
        var AccessToken = _tokenService.GenerateAccessToken(user, roles);
        var RefreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = RefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return new LoginResponseDto
        {
            AccessToken = AccessToken,
            RefreshToken = RefreshToken,
            RefreshTokenExpiryDate = user.RefreshTokenExpiryTime
        };
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] TokenRequestDto request)
    {
        if (request is null)
            return BadRequest("Invalid client request.");

        var principal = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
        if (principal == null)
            return BadRequest("Invalid access token. Please re-login.");

        var userId = principal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            return BadRequest("Invalid access token data. Please re-login.");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            return BadRequest("Invalid access token data. Please re-login.");

        var roles = await _userManager.GetRolesAsync(user);
        var newAccessToken = _tokenService.GenerateAccessToken(user, roles);
        var newRefreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userManager.UpdateAsync(user);

        return Ok(new LoginResponseDto
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            RefreshTokenExpiryDate = user.RefreshTokenExpiryTime
        });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId == null)
            return Unauthorized();

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
            return Unauthorized();

        user.RefreshToken = null;
        user.RefreshTokenExpiryTime = DateTime.MinValue;

        await _userManager.UpdateAsync(user);
        return Ok(new { message = "Logged out successfully." });
    }

    [HttpPost("register")]
    public async Task<IActionResult> RegisterAsync(RegisterDto request, [FromQuery] string? returnUrl)
    {
        if (request is null || 
            string.IsNullOrWhiteSpace(request.FirstName) || 
            string.IsNullOrWhiteSpace(request.LastName) || 
            string.IsNullOrWhiteSpace(request.UserName) || 
            string.IsNullOrWhiteSpace(request.Email) || 
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Invalid data sent.");
        }
        
        IEnumerable<IdentityError>? identityErrors;

        var user = CreateUser();

        using var transaction = await _context.Database.BeginTransactionAsync();
        {
            try
            {   
                user.FirstName = request.FirstName;
                user.LastName = request.LastName;
                user.NormalizedFirstName = request.FirstName.ToUpperInvariant();
                user.NormalizedLastName = request.LastName.ToUpperInvariant();
                user.CreatedAt = DateTime.UtcNow;

                await _userStore.SetUserNameAsync(user, request.UserName, CancellationToken.None);
                var emailStore = GetEmailStore();
                await emailStore.SetEmailAsync(user, request.Email, CancellationToken.None);

                var result = await _userManager.CreateAsync(user, request.Password);

                if (!result.Succeeded)
                {
                    await transaction.RollbackAsync();
                    identityErrors = result.Errors;
                    return BadRequest(identityErrors);
                }

                const string userRole = "User";
                if (!await _roleManager.RoleExistsAsync(userRole))
                {
                    await _roleManager.CreateAsync(new IdentityRole(userRole));
                }

                var roleResult = await _userManager.AddToRoleAsync(user, userRole);
                if (!roleResult.Succeeded)
                {
                    await transaction.RollbackAsync();
                    identityErrors = roleResult.Errors;
                    return BadRequest(identityErrors);
                }

                await transaction.CommitAsync();                
            }
            catch (Exception ex)
            {
                try 
                { 
                    await transaction.RollbackAsync(); 
                } catch 
                { 
                    /* Ignore zombie transaction errors */ 
                }
                _logger.LogError(ex, "Registration Failed during DB Transaction.");
                return BadRequest(new[] { new IdentityError { Description = "An error occurred during user creation." } });
            }
        }

        try
        {
            _logger.LogInformation("User created successfully. Preparing email...");

            var userId = await _userManager.GetUserIdAsync(user);
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

           
            var clientUrl = _identitySettings.CallbackUrl;
            var confirmUrl = _identitySettings.FrontEndConfirmAccountUrl;
            var queryParams = new Dictionary<string, string?>
            {
                { "userId", userId },
                { "code", code },
                { "returnUrl", returnUrl }
            };

            var callbackUrl = QueryHelpers.AddQueryString($"{clientUrl}/{confirmUrl}", queryParams);

            await _email.SendConfirmationLinkAsync(user, request.Email, HtmlEncoder.Default.Encode(callbackUrl));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "User created, but Email Confirmation failed to send: {Email}.", user.Email);

            return Ok(new { message = "User created but email has failed to send. Please contact support." });
        }
        return NoContent();
    }

    private AppUser CreateUser()
    {
        try
        {
            return Activator.CreateInstance<AppUser>();
        }
        catch
        {
            throw new InvalidOperationException($"Can't create an instance of '{nameof(AppUser)}'. " +
                $"Ensure that '{nameof(AppUser)}' is not an abstract class and has a paramterless constructor.");
        }
    }

    private IUserEmailStore<AppUser> GetEmailStore()
    {
        if (!_userManager.SupportsUserEmail)
        {
            throw new NotSupportedException("The default UI requires a user store with email support.");
        }

        return (IUserEmailStore<AppUser>)_userStore;
    }
}
