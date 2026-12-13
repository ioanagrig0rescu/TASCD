using System.Security.Claims;
using Cursuri.Models;

namespace Cursuri.Services;

// Singurul loc în care un cont al platformei devine identitatea sesiunii (un ClaimsPrincipal).
public static class UserPrincipal
{
    public static ClaimsPrincipal Create(IdentityRecord account, ClaimsPrincipal token)
    {
        // Ce afirmă platforma despre contul ei: issuer Cursuri.
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, account.IdentifierIn(Contexts.Cursuri)!, ClaimValueTypes.String, Contexts.Cursuri),
            new(ClaimTypes.Name, account.Attribute("nume")!, ClaimValueTypes.String, Contexts.Cursuri),
        };

        var matricol = account.IdentifierIn(Contexts.Secretariat);
        if (matricol is not null)
            claims.Add(new Claim("matricol", matricol, ClaimValueTypes.String, Contexts.Cursuri));

        // Ce afirmă Keycloak: păstrăm issuer-ul din token (adresa realm-ului).
        if (token.FindFirst("sub") is { } sub)
            claims.Add(new Claim("sub", sub.Value, ClaimValueTypes.String, sub.Issuer));

        // Rolurile nu mai vin din cont, ci din rolurile clientului cursuri (claim-ul "roles" din ID token).
        foreach (var role in token.FindAll("roles"))
            claims.Add(new Claim(ClaimTypes.Role, role.Value, ClaimValueTypes.String, role.Issuer));

        var identity = new ClaimsIdentity(claims, "Keycloak", ClaimTypes.Name, ClaimTypes.Role);
        return new ClaimsPrincipal(identity);
    }
}
