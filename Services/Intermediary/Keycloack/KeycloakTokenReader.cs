using Microsoft.Net.Http.Headers;
using System.IdentityModel.Tokens.Jwt;

namespace cartint_api.Services.Intermediary.Keycloack;

public class KeycloakTokenReader(IHttpContextAccessor httpContextAccessor)
{
    private readonly IHttpContextAccessor _httpContextAccessor =
        httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));

    public JwtSecurityToken? DecodeToken()
    {
        var handler = new JwtSecurityTokenHandler();
        var session = _httpContextAccessor.HttpContext?.Request.Headers[HeaderNames.Authorization].ToString();
        if (string.IsNullOrEmpty(session)) return null;
        var token = handler.ReadJwtToken(session.Replace("Bearer ", string.Empty));
        return token;
    }

    public string? GetTokenString()
    {
        var session = _httpContextAccessor.HttpContext?.Request.Headers[HeaderNames.Authorization].ToString();
        return session?.Replace("Bearer ", string.Empty);
    }
}