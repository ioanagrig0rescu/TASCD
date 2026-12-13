# Exercitiul 17 - Platforma de cursuri trece la Keycloak

Ramura: `keycloak`. Aplicatia: `01-autentificare-locala/platforma-cursuri`. Realm: `universitate`, client `cursuri`.

---

## Cerinta 1 - Clientul `cursuri`

| Setare | Valoare |
|---|---|
| Protocol | OpenID Connect |
| Client authentication | ON (client confidential) |
| Authentication flow | doar Standard flow (Direct access grants OFF) |
| PKCE | S256 |
| Valid redirect URIs | `https://localhost:7101/signin-oidc` |
| Valid post logout redirect URIs | `https://localhost:7101/signout-callback-oidc` |
| Web origins | `https://localhost:7101` |
| Full scope allowed (`cursuri-dedicated`) | OFF |

Clientii `secretariat` si `biblioteca` si fisierul `deploy/keycloak/realm-universitate.json` nu au fost modificati.

## Cerinta 2 - Roluri si atribuiri

Roluri de client (`cursuri`):

| Rol | Descriere |
|---|---|
| `student` | Student enrolled in courses |
| `profesor` | Teacher who runs courses |
| `administrator` | Administers the course platform |

Atribuiri:

| Cine | Cum primeste rolul |
|---|---|
| toti studentii (inclusiv Ana, `s2026001`) | grupul `studenti` are rolul `cursuri:student`; nicio modificare per utilizator |
| Andreea Vasile (`andreea.vasile`) | membra in grupul `profesori`, care are rolul `cursuri:profesor` |
| Ioana Marin (`ioana.marin`) | membra in grupul `administratori-cursuri`, care are rolul `cursuri:administrator` |

**De ce grup pentru administrator:** am acordat rolul `cursuri:administrator` prin grupul `administratori-cursuri`, nu direct, pentru ca rolul sa fie legat de o functie, nu de o persoana: un al doilea administrator primeste drepturile doar prin adaugarea in grup, iar membrii grupului arata dintr-o privire cine are acces administrativ.

## Cerinta 3 - Claim-urile din token

Mapper-e adaugate pe scope-ul dedicat `cursuri-dedicated`:

| Mapper | Tip | Claim | Configurare |
|---|---|---|---|
| `cursuri roles` | User Client Role | `roles` | Client ID `cursuri`, Multivalued ON, String, Add to ID token ON |
| `student_id` | User Attribute | `student_id` | atributul `student_id`, String, Add to ID token ON |

### Ana (`s2026001`) - inainte de mapper-e

![Evaluate Ana inainte](imagini/ex17-evaluate-ana-inainte.png)

ID token-ul nu contine `roles` si `student_id`:

```json
{
  "exp": 1797192199,
  "iat": 1797192079,
  "jti": "23722f54-8ed7-75ec-f15d-e3d34af3e284",
  "iss": "http://localhost:8080/realms/universitate",
  "aud": "cursuri",
  "sub": "e9157ee7-1070-4089-8889-5ef65ce89ce2",
  "typ": "ID",
  "azp": "cursuri",
  "sid": "Io-rKOk7n17W69GY5usiT9BN",
  "acr": "1",
  "email_verified": true,
  "name": "Ana Popescu",
  "preferred_username": "s2026001",
  "given_name": "Ana",
  "family_name": "Popescu",
  "email": "ana.popescu@student.universitate.local"
}
```

### Ana (`s2026001`) - dupa mapper-e

![Evaluate Ana dupa](imagini/ex17-evaluate-ana-dupa.png)

Apar `"roles": ["student"]` si `"student_id": "S2026001"`. Nu apare niciun rol al clientilor `secretariat` sau `biblioteca` (Full scope allowed este OFF).

```json
{
  "exp": 1797192543,
  "iat": 1797192423,
  "jti": "onrtna:a2fe074a-edfd-3b76-0c62-2c27b9087f81",
  "iss": "http://localhost:8080/realms/universitate",
  "sub": "e9157ee7-1070-4089-8889-5ef65ce89ce2",
  "typ": "Bearer",
  "azp": "cursuri",
  "sid": "LOG05yWPCOfe4PSSQgp41vh9",
  "acr": "1",
  "allowed-origins": ["https://localhost:7101"],
  "resource_access": {
    "cursuri": { "roles": ["student"] }
  },
  "scope": "openid profile email",
  "email_verified": true,
  "roles": ["student"],
  "name": "Ana Popescu",
  "student_id": "S2026001",
  "preferred_username": "s2026001",
  "given_name": "Ana",
  "family_name": "Popescu",
  "email": "ana.popescu@student.universitate.local"
}
```

### Andreea Vasile (`andreea.vasile`)

![Evaluate Andreea](imagini/ex17-evaluate-andreea.png)

`"roles": ["profesor"]`, fara `student_id`.

```json
{
  "exp": 1797192603,
  "iat": 1797192483,
  "jti": "onrtna:b6bc7560-e011-f7b6-53eb-07f67625da90",
  "iss": "http://localhost:8080/realms/universitate",
  "sub": "31e72d44-962d-4c83-9ecd-af6bbfaddba5",
  "typ": "Bearer",
  "azp": "cursuri",
  "sid": "AIiY9G-uAt1fEJxwpqGa8EQ6",
  "acr": "1",
  "allowed-origins": ["https://localhost:7101"],
  "resource_access": {
    "cursuri": { "roles": ["profesor"] }
  },
  "scope": "openid profile email",
  "email_verified": true,
  "roles": ["profesor"],
  "name": "Andreea Vasile",
  "preferred_username": "andreea.vasile",
  "given_name": "Andreea",
  "family_name": "Vasile",
  "email": "andreea.vasile@universitate.local"
}
```

### Ioana Marin (`ioana.marin`)

![Evaluate Ioana Marin](imagini/ex17-evaluate-ioana-marin.png)

`"roles": ["administrator"]`, fara `student_id`.

```json
{
  "exp": 1797192854,
  "iat": 1797192734,
  "jti": "bf8765eb-6ddf-ce86-63e3-c6ad3443aa87",
  "iss": "http://localhost:8080/realms/universitate",
  "aud": "cursuri",
  "sub": "ed4dc5e6-06ce-47eb-97e5-5fdb5715b17a",
  "typ": "ID",
  "azp": "cursuri",
  "sid": "SdRK9u8NCDkyWtLrU1g1hQD2",
  "acr": "1",
  "email_verified": true,
  "roles": ["administrator"],
  "name": "Ioana Marin",
  "preferred_username": "ioana.marin",
  "given_name": "Ioana",
  "family_name": "Marin",
  "email": "ioana.marin@universitate.local"
}
```

| Utilizator | `roles` | `student_id` |
|---|---|---|
| Ana (`s2026001`) | `["student"]` | `S2026001` |
| Andreea Vasile | `["profesor"]` | - |
| Ioana Marin | `["administrator"]` | - |

## Cerinta 4 - OIDC in cod

- Pachet: `Microsoft.AspNetCore.Authentication.OpenIdConnect` versiunea `10.0.15` (11.0.0 nu functioneaza pe net10.0).
- `appsettings.json`: `Keycloak:Authority` = `http://localhost:8080/realms/universitate`, `Keycloak:ClientId` = `cursuri`.
- Secretul clientului: doar in user-secrets, cheia `Keycloak:ClientSecret`.
- `Program.cs`: cookie-ul este schema implicita, OIDC este schema de challenge; authorization code + PKCE, `SaveTokens = true`, `MapInboundClaims = false`, `NameClaimType = "preferred_username"`, `RoleClaimType = "roles"`.
- Eroarea "The MetadataAddress or Authority must use HTTPS unless disabled for development by setting RequireHttpsMetadata=false" apare pentru ca Keycloak ruleaza local pe http; am setat `RequireHttpsMetadata = false` doar in mediul Development.
- Cookie-ul are nume propriu (`cursuri.session`), ca vechiul `.AspNetCore.Cookies` din versiunea cu parole sa nu mai fie acceptat.
- `Login` face challenge spre Keycloak; `returnUrl` este acceptat doar daca `Url.IsLocalUrl` il valideaza.
- `Logout` iese atat din cookie, cat si din sesiunea Keycloak (schemele Cookies si OpenIdConnect).

## Cerinta 5 - Legarea contului de pe platforma

In `OnTokenValidated` (`Cursuri/Services/KeycloakAccountMapping.cs`): studentii sunt gasiti dupa `student_id` (metoda noua `FindByMatricol`), personalul dupa `preferred_username`. Principalul este construit cu `UserPrincipal.Create(account, token)`: claim-urile contului au issuer `Cursuri`, iar `sub` si rolurile pastreaza issuer-ul din token.

**Decizia pentru cine nu are cont pe platforma:** nu se creeaza conturi automat si nu se deschide sesiune; utilizatorul este trimis pe pagina `/Account/NoAccount`, care explica situatia. Cine are cont pe platforma ramane decizia platformei (un student inmatriculat nu este automat inscris la cursuri), iar un cont creat din token ar ascunde greselile de configurare. Sesiunea Keycloak ramane deschisa; refuzul este doar al platformei.

| Caz | Rezultat asteptat | Rezultat observat |
|---|---|---|
| Ana (`s2026001`) | intra, rol `student` | intra; header "AP Ana Popescu - student" |
| Andreea Vasile | intra, rol `profesor` | intra; header "AV Andreea Vasile - profesor"; fara meniul Users |
| Ioana Marin | intra, rol `administrator`, vede Users | intra; header "IM Ioana Marin - administrator"; vede meniul si pagina Users |
| Ioana Stan (`S2026003`, inmatriculata, fara cont pe platforma) | pagina "No account on the course platform" | Keycloak a autentificat-o, platforma a afisat "No account on the course platform" |
| Elena Dumitru (cont pe platforma, fara cont Keycloak) | Keycloak refuza autentificarea; contul ei de pe platforma ramane orfan | Keycloak: "Invalid username or password"; nu poate intra deloc |

Observatie la Ioana Stan: platforma a refuzat-o, dar sesiunea Keycloak a ramas deschisa. La urmatorul "Log in", Keycloak a autentificat-o automat din nou ca Ioana Stan, fara parola, iar pe platforma nu exista buton de Log out. Sesiunea s-a inchis doar prin inchiderea ferestrei sau prin endpoint-ul de logout al Keycloak.

**Andreea Vasile:**

![Login Andreea](imagini/ex17-login-andreea.png)

**Ioana Marin:**

![Users Ioana Marin](imagini/ex17-users-ioana-marin.png)

**Ioana Stan:**

![No account Ioana Stan](imagini/ex17-noaccount-ioana-stan.png)

**Elena Dumitru:**

![Elena Dumitru refuzata](imagini/ex17-elena-dumitru-refuzata.png)

**"Who am I" pentru Ana:**

![Who am I Ana](imagini/ex17-whoami-ana.png)

| Type | Value | Issuer |
|---|---|---|
| nameidentifier | ana.popescu | Cursuri |
| name | Ana Popescu | Cursuri |
| matricol | S2026001 | Cursuri |
| sub | e9157ee7-1070-4089-8889-5ef65ce89ce2 | http://localhost:8080/realms/universitate |
| role | student | http://localhost:8080/realms/universitate |

## Cerinta 6 - Fara inregistrare

Au fost sterse: actiunile `Register`, metoda `Register` din registru, `MaxAccounts`, `RegisterViewModel`, view-ul `Register.cshtml` si butonul Register din header. Pagina `/Account/Register` nu mai exista: cererea intoarce 404.

![Register 404](imagini/ex17-register-404.png)

**Identitate afirmata de utilizator vs. identitate centralizata:** In exercitiul 15, oricine isi crea singur un cont, iar numele si matricolul erau afirmate de utilizator (issuer `Self-asserted`): platforma le pastra fara ca cineva sa le fi verificat. Un student putea declara matricolul altcuiva, iar pagina Users putea doar sa semnaleze nepotrivirea cu registrul Secretariatului. Acum identitatea este centralizata: contul Keycloak al studentului este creat de Secretariat, sursa autoritara, iar `student_id` este un atribut pe care utilizatorul nu il poate modifica. Platforma nu mai accepta declaratii, ci primeste afirmatii semnate de un issuer in care are incredere. Pretul este ca nimeni nu mai poate intra fara sa fi fost creat de o autoritate, dar pentru o platforma universitara exact asta este cerinta.

## Cerinta 7 - Fara parole

Au fost sterse: `VerifyPassword`, `PasswordHasher`, dictionarul cu hash-uri, configurarea `Platform:AdminPassword`, `ResetPassword`, `LoginViewModel` si view-ul `Login.cshtml`. `git grep` pentru acesti termeni nu intoarce nimic (dupa comanda urmeaza direct promptul):

![git grep gol](imagini/ex17-git-grep.png)

**Responsabilitati la care platforma a renuntat** (acum apartin lui Keycloak sau Secretariatului):
- stocarea si hash-uirea parolelor, politica de parole
- verificarea parolei la autentificare si protectia la incercari repetate
- resetarea parolei si parolele temporare
- autentificarea cu doi factori (TOTP)
- crearea conturilor de identitate si verificarea emailului
- acordarea si schimbarea rolurilor
- dezactivarea si stergerea identitatii

**Responsabilitati pastrate de platforma:**
- sesiunea proprie (cookie-ul `cursuri.session` si expirarea lui)
- legarea identitatii Keycloak de contul de pe platforma (`OnTokenValidated`, `FindByMatricol`)
- decizia pentru persoanele autentificate fara cont pe platforma
- autorizarea pe pagini (`[Authorize]`, `[Authorize(Roles = "administrator")]`)
- datele proprii: conturile platformei si cursurile
- validarea `returnUrl` si protectia anti-forgery la logout
- pastrarea secretului clientului (user-secrets)

## Cerinta 8 - Pagina Users

Pagina `/Admin/Users` este doar de citire: fara schimbarea rolului, resetarea parolei si stergerea contului. `[Authorize(Roles = "administrator")]` a ramas.

| Cine | Rezultat asteptat | Rezultat observat |
|---|---|---|
| Andreea Vasile | Access denied | Access denied: "You are logged in as Andreea Vasile, but your role does not allow this page." |
| Ioana Marin | vede pagina | vede pagina, doar de citire: Username, Name, Matricol, Secretariat check, fara butoane de rol / reset / delete |
| vizitator neautentificat | redirectionat la Keycloak | redirectionat la pagina de login Keycloak |

**Andreea pe `/Admin/Users`:**

![Users Andreea access denied](imagini/ex17-users-andreea-access-denied.png)

**Ioana Marin pe `/Admin/Users`:** captura de la cerinta 5 (`imagini/ex17-users-ioana-marin.png`).

| Operatie | Pagina Users (exercitiul 16) | Consola Keycloak (acum) |
|---|---|---|
| Crearea unui cont | nu exista; conturile noi veneau doar din Register, create de utilizator | Users -> Add user (personal) sau Secretariatul prin Admin API (studenti) |
| Schimbarea rolului | select + Save; rolul era in registrul platformei si ajungea in sesiune la urmatorul login | Role mapping pe utilizator sau pe grup (`studenti`, `profesori`, `administratori-cursuri`); ajunge in token la urmatorul login |
| Resetarea parolei | parola temporara generata si afisata administratorului | Credentials -> Reset password (cu Temporary) sau email de resetare; platforma nu vede niciodata parola |
| Stergerea contului | Delete: sterge contul si hash-ul parolei din memorie | Delete user sau dezactivare (Enabled OFF) + incheierea sesiunilor; contul de pe platforma ramane si trebuie curatat separat |

## Cerinta 9 - Copii si surse autoritare

Toate claim-urile din "Who am I" sunt copii pastrate in cookie-ul platformei la momentul autentificarii. `nameidentifier`, `name` si `matricol` sunt copii din registrul platformei (`InMemoryPlatformRegistry`), iar matricolul are originalul in registrul Secretariatului. `sub` si `role` sunt copii din ID token-ul emis de Keycloak, care le-a calculat la randul lui din contul utilizatorului si din rolurile acordate. Pentru rolul Anei, sursa autoritara este Keycloak: rolul `cursuri:student` vine din apartenenta ei la grupul `studenti`. Platforma nu mai poate schimba rolul; doar citeste copia, care ramane neschimbata pana la urmatoarea autentificare. Cat timp cookie-ul este valid (30 de minute, cu expirare glisanta), o schimbare facuta in Keycloak nu se vede pe platforma.

**Experimentul 1 - Ana scoasa din grupul `studenti`:**

| Moment | Rezultat asteptat | Rezultat observat |
|---|---|---|
| inainte de re-login (refresh) | inca apare `role = student` | in header apare inca "Ana Popescu - student" |
| dupa logout + login | niciun claim `role`; Ana intra, pentru ca are cont pe platforma | Ana intra, dar in header nu mai apare niciun rol |
| Ana readaugata in `studenti` | da | da |

Inainte de re-login:

![Ana inainte de re-login](imagini/ex17-exp1-ana-inainte-relogin.png)

Dupa re-login:

![Ana dupa re-login](imagini/ex17-exp1-ana-dupa-relogin.png)

**Experimentul 2 - Ioana Marin pierde rolul `cursuri:administrator`, cu pagina Users deschisa:**

| Moment | Rezultat asteptat | Rezultat observat |
|---|---|---|
| refresh, fara re-login | Ioana este inca administrator | in header apare inca "Ioana Marin - administrator", iar meniul Users este vizibil |
| dupa logout + login | Access denied pe Users | in header nu mai apare niciun rol, iar meniul Users a disparut |
| Ioana readaugata in `administratori-cursuri` | da | da |

Inainte de re-login:

![Ioana inainte de re-login](imagini/ex17-exp2-ioana-inainte-relogin.png)

Dupa re-login:

![Ioana dupa re-login](imagini/ex17-exp2-ioana-dupa-relogin.png)

**Concluzie din experimente:** schimbarea facuta in Keycloak (sursa autoritara) nu ajunge pe platforma cat timp cookie-ul cu copia veche este valid; devine vizibila abia la o noua autentificare, cand platforma primeste un ID token nou.
