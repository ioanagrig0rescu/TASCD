using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cursuri.Controllers;

public class AccountController : Controller
{
    // Nu mai există formular: autentificarea o face Keycloak.
    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        // Doar adrese locale, ca linkul de login să nu poată trimite utilizatorul pe alt site (open redirect).
        var target = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Action("Index", "Home");
        return Challenge(new AuthenticationProperties { RedirectUri = target },
            OpenIdConnectDefaults.AuthenticationScheme);
    }

    [Authorize]
    public IActionResult Me()
    {
        return View(User.Claims);
    }

    public IActionResult AccessDenied()
    {
        return View();
    }

    // Persoana s-a autentificat în Keycloak, dar nu are cont pe platformă (vezi KeycloakAccountMapping).
    public IActionResult NoAccount()
    {
        return View();
    }

    // Ieșirea din aplicație (cookie) ȘI din sesiunea Keycloak (RP-initiated logout).
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        return SignOut(new AuthenticationProperties { RedirectUri = Url.Action("Index", "Home") },
            CookieAuthenticationDefaults.AuthenticationScheme, OpenIdConnectDefaults.AuthenticationScheme);
    }
}
