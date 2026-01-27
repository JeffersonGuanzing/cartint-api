using Microsoft.AspNetCore.Authentication;
using Newtonsoft.Json;
using System.Security.Claims;

namespace cartint_api.Services.Auxillary.Helpers;

public class ClaimsTransformer : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        // Flatten realm_access because the Microsoft identity model doesn't support nested claims.
        // Map it to the Microsoft identity model, as automatic JWT bearer token mapping is already processed here.
        var claimsIdentity = principal.Identity as ClaimsIdentity;

        // Return early if claimsIdentity is null or not authenticated
        if (claimsIdentity?.IsAuthenticated != true) return Task.FromResult(principal);

        // Find the realm_access claim
        var realmAccessClaim = claimsIdentity.FindFirst(claim => claim.Type == "realm_access");
        if (realmAccessClaim == null) return Task.FromResult(principal);

        // Deserialize the realm_access claim value
        var realmAccessAsDict = JsonConvert.DeserializeObject<Dictionary<string, string[]>>(realmAccessClaim.Value);
        if (realmAccessAsDict == null || !realmAccessAsDict.TryGetValue("roles", out var roles))
            return Task.FromResult(principal);

        // Add roles as claims
        foreach (var role in roles) claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role));

        return Task.FromResult(principal);
    }
}