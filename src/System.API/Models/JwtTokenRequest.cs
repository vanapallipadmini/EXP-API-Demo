namespace SystemAPI.Models;

public class JwtTokenRequest
{
    public string ClientId { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string Scope { get; set; } = string.Empty;
}
