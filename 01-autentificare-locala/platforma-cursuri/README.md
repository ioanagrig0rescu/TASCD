# Platforma de cursuri (Cursuri)

Platforma de cursuri online a universității de laborator, a treia aplicație alături de Secretariat și Biblioteca din [`../../02-identitate-federata-keycloak/`](../../02-identitate-federata-keycloak/). Este o aplicație ASP.NET Core MVC (.NET 10), cu datele ținute în memorie și cu autentificarea delegată lui Keycloak (pe ramura `keycloak`). Aspectul vine din foaia de stil comună `universitate.css`, cu tema `app-cursuri`.

Este starea finală a exercițiilor 1-16 din cursul **Tehnologii pentru Asigurarea Securității și Confidențialității Datelor**: fiecare exercițiu corespunde unui pas (un commit), de la proiectul gol până la administrarea utilizatorilor.

| Exercițiile | Ce adaugă |
|---|---|
| 1-3 | proiectul, tema universității, log-ul cererilor (middleware) |
| 4-5 | catalogul cursurilor (`/Courses`) și serviciul `ICourseCatalog` |
| 6-9 | modelul identității, registrul platformei (`/People`), registrul simulat al secretariatului (`/Secretariat`), aceeași persoană în două contexte |
| 10 | căutarea după numele de utilizator (identificarea) |
| 11-14 | formularul de autentificare, parola verificată cu `PasswordHasher`, cookie-ul de autentificare, pagina „Who am I" (`/Account/Me`), sign-out-ul și paginile care cer autentificare |
| 15 | înregistrarea (`/Account/Register`): conturi create de utilizatori, cu numele și matricolul declarate de ei (issuer `Self-asserted`) |
| 16 | rolurile `student`, `profesor`, `administrator` și pagina „Users" (`/Admin/Users`, doar pentru administratori): schimbarea rolului, resetarea parolei, ștergerea contului și verificarea cu registrul secretariatului |
| 17 | (ramura `keycloak`) autentificarea prin Keycloak: clientul `cursuri`, roluri de client, fără înregistrare și fără parole pe platformă, pagina „Users" doar de citire |

## Pornire

Cerințe: SDK-ul .NET 10 și certificatul de dezvoltare HTTPS (`dotnet dev-certs https --trust`). Din acest folder:

```bash
dotnet run --project Cursuri --launch-profile https
```

Aplicația ascultă pe https://localhost:7101 (și pe http://localhost:5101, redirecționat spre HTTPS). Pentru lucru, `dotnet watch --project Cursuri` o repornește la fiecare fișier salvat.

## Autentificarea prin Keycloak (exercițiul 17, ramura `keycloak`)

Platforma nu mai păstrează parole și nu mai are înregistrare. Autentificarea o face Keycloak (realm-ul `universitate`, clientul confidențial `cursuri`, authorization code + PKCE), pornit din `02-identitate-federata-keycloak/deploy` cu `docker compose up -d`. Secretul clientului stă în user-secrets:

```bash
dotnet user-secrets set "Keycloak:ClientSecret" "<secretul din Keycloak>" --project Cursuri
```

Rolurile (`student`, `profesor`, `administrator`) sunt roluri ale clientului `cursuri` în Keycloak și ajung în aplicație prin claim-ul `roles` din ID token. La autentificare, platforma găsește contul propriu după `student_id` (studenții) sau după `preferred_username` (personalul); cine nu are cont pe platformă vede pagina `/Account/NoAccount`.

| Utilizator pe platformă | Nume | Matricol | Contul Keycloak |
|---|---|---|---|
| `ana.popescu` | Ana Popescu | `S2026001` | `s2026001` (creat de Secretariat) |
| `mihai.dumitrescu` | Mihai Dumitrescu | `S2026002` | `s2026002` (creat de Secretariat) |
| `elena.dumitru` | Elena Dumitru | `S2024017` | nu există |
| `andreea.vasile` | Andreea Vasile | - | `andreea.vasile` |
| `victor.neagu` | Victor Neagu | - | nu există |
| `ioana.marin` | Ioana Marin | - | `ioana.marin` |

Secretariatul este simulat în aceeași aplicație (`InMemorySecretariatRegistry`); toate datele, inclusiv CNP-urile, sunt inventate. Pagina „Users" (`/Admin/Users`, doar pentru rolul `administrator`) este doar de citire.
