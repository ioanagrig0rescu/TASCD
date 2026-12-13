using Cursuri.Models;
using Cursuri.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cursuri.Controllers;

// Pagina Users este acum doar de citire: crearea conturilor de identitate, rolurile, parolele și
// dezactivarea lor se fac în Keycloak (consola de administrare sau Secretariatul), nu pe platformă.
[Authorize(Roles = "administrator")]
public class AdminController(IPlatformRegistry platform, ISecretariatRegistry secretariat) : Controller
{
    public IActionResult Users()
    {
        var rows = platform.GetAll()
            .Select(account => new UserRow(account, CheckWithSecretariat(account)))
            .ToList();
        return View(rows);
    }

    // Ce ar face un om de la secretariat: compară contul cu registrul autoritar.
    private string CheckWithSecretariat(IdentityRecord account)
    {
        var matricol = account.IdentifierIn(Contexts.Secretariat);
        if (matricol is null)
            return "-";
        var student = secretariat.FindByMatricol(matricol);
        if (student is null)
            return "Unknown matricol";
        return student.Attribute("nume") == account.Attribute("nume") ? "Matches" : "Name differs";
    }
}
