using Microsoft.AspNetCore.Authentication.OpenIdConnect;

namespace Cursuri.Services;

// Puntea dintre identitatea dovedită de Keycloak și contul de pe platformă.
public static class KeycloakAccountMapping
{
    public static Task OnTokenValidated(TokenValidatedContext context)
    {
        var token = context.Principal!;
        var platform = context.HttpContext.RequestServices.GetRequiredService<IPlatformRegistry>();

        // Studenții sunt găsiți după matricol (student_id, atribut scris de Secretariat, needitabil de utilizator);
        // personalul (profesori, administrator) după numele de utilizator din Keycloak.
        var studentId = token.FindFirst("student_id")?.Value;
        var username = token.FindFirst("preferred_username")?.Value;
        var account = studentId is not null
            ? platform.FindByMatricol(studentId)
            : username is not null ? platform.FindByUsername(username) : null;

        if (account is null)
        {
            // DECIZIE: fără cont pe platformă, nu deschidem o sesiune. Nu creăm automat conturi: cine are cont
            // pe platformă rămâne decizia platformei (un student înmatriculat nu este automat înscris la cursuri),
            // iar un cont creat din token ar ascunde greșelile de configurare (de exemplu, un matricol lipsă).
            // Trimitem utilizatorul pe o pagină care explică situația, în loc de o eroare generică (context.Fail).
            // Atenție: sesiunea Keycloak rămâne deschisă; refuzul este doar al platformei.
            context.HandleResponse();
            context.Response.Redirect("/Account/NoAccount");
            return Task.CompletedTask;
        }

        context.Principal = UserPrincipal.Create(account, token);
        return Task.CompletedTask;
    }
}
