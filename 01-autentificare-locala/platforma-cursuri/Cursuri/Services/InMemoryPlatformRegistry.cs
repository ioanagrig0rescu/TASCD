using Cursuri.Models;

namespace Cursuri.Services;

// Conturile platformei. Cine este persoana o dovedește Keycloak; rolurile le acordă tot Keycloak (clientul cursuri).
// Platforma păstrează doar ce este al ei: numele de utilizator pe platformă și legătura cu matricolul.
public class InMemoryPlatformRegistry : IPlatformRegistry
{
    // Lista nu se mai schimbă după pornire (nu mai există înregistrare, schimbarea rolului sau ștergere),
    // deci citirea simultană din mai multe cereri este sigură fără zăvor.
    private readonly IReadOnlyList<IdentityRecord> accounts =
    [
        Account("ana.popescu", "Ana Popescu", "S2026001"),
        Account("mihai.dumitrescu", "Mihai Dumitrescu", "S2026002"),
        Account("elena.dumitru", "Elena Dumitru", "S2024017"),
        Account("andreea.vasile", "Andreea Vasile", null),
        Account("victor.neagu", "Victor Neagu", null),
        Account("ioana.marin", "Ioana Marin", null),
    ];

    public IReadOnlyList<IdentityRecord> GetAll() => accounts;

    public IdentityRecord? FindByUsername(string username) =>
        accounts.FirstOrDefault(a => a.IdentifierIn(Contexts.Cursuri) == username);

    public IdentityRecord? FindByMatricol(string matricol) =>
        accounts.FirstOrDefault(a => a.IdentifierIn(Contexts.Secretariat) == matricol);

    private static IdentityRecord Account(string username, string name, string? matricol)
    {
        var record = new IdentityRecord(Contexts.Cursuri);
        record.Identifiers.Add(new Identifier(Contexts.Cursuri, username));
        if (matricol is not null)
            record.Identifiers.Add(new Identifier(Contexts.Secretariat, matricol));
        record.Attributes.Add(new IdentityAttribute("nume", name, Contexts.Cursuri));
        return record;
    }
}
