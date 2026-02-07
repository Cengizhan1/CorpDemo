namespace NetStarter.Application.DTOs.Auth;

public class AuthResponse
{
    public string AccessToken { get; set; } = default!;
    public string RefreshToken { get; set; } = default!;
    public DateTime AccessTokenExpiration { get; set; }
    public string Email { get; set; } = default!;
    public List<string> Roles { get; set; } = [];
}
