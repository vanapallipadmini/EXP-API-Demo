namespace SystemAPI.Models;

public class JwtTokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public int ExpiresIn { get; set; }
    public string? Scope { get; set; }
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
}
