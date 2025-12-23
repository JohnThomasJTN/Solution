namespace Domain.DTOs;

public record LoginDto(string UserName, string Password);

public record RegisterDto(string FirstName, string LastName, string UserName, string Email, string Password);

public record TokenRequestDto(string AccessToken, string RefreshToken);

public record LoginResponseDto
{
    public LoginResponseDto() { }

    public LoginResponseDto(string accessToken, string refreshToken, DateTime refreshTokenExpiryDate)
    {
        AccessToken = accessToken;
        RefreshToken = refreshToken;
        RefreshTokenExpiryDate = refreshTokenExpiryDate;
    }

    public LoginResponseDto(int statusCode, string errorMessage)
    {
        StatusCode = statusCode;
        ErrorMessage = errorMessage;
    }

    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime RefreshTokenExpiryDate { get; set; } 
    public int StatusCode { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}
