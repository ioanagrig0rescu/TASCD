using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Cursuri.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<ICourseCatalog, InMemoryCourseCatalog>();
builder.Services.AddSingleton<IPlatformRegistry, InMemoryPlatformRegistry>();
builder.Services.AddSingleton<ISecretariatRegistry, InMemorySecretariatRegistry>();

// Autentificarea: Keycloak dovedește cine este utilizatorul (OIDC), iar platforma ține sesiunea într-un cookie.
// Cookie-ul rămâne schema implicită (citit la fiecare cerere); OIDC este folosit doar pentru challenge.
builder.Services.AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie(options =>
    {
        // Nume propriu: cookie-ul vechi (.AspNetCore.Cookies) din versiunea cu parole nu mai este acceptat.
        options.Cookie.Name = "cursuri.session";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = true;
    })
    .AddOpenIdConnect(options =>
    {
        var keycloak = builder.Configuration.GetSection("Keycloak");
        options.Authority = keycloak["Authority"];
        options.ClientId = keycloak["ClientId"];
        options.ClientSecret = keycloak["ClientSecret"]; // din user-secrets, nu din appsettings.json

        // Keycloak rulează local pe http. Fără această linie: "The MetadataAddress or Authority must use HTTPS
        // unless disabled for development by setting RequireHttpsMetadata=false." O oprim doar în Development.
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();

        options.ResponseType = OpenIdConnectResponseType.Code; // authorization code
        options.UsePkce = true;                                  // + PKCE (S256)
        options.SaveTokens = true;
        options.GetClaimsFromUserInfoEndpoint = false;           // ID token-ul are deja claim-urile noastre
        options.MapInboundClaims = false;                        // păstrăm numele claim-urilor din Keycloak

        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");

        options.TokenValidationParameters.NameClaimType = "preferred_username";
        options.TokenValidationParameters.RoleClaimType = "roles";

        // Token-ul spune cine este persoana; aici găsim contul ei pe platformă.
        options.Events.OnTokenValidated = KeycloakAccountMapping.OnTokenValidated;
    });

var app = builder.Build();

// Log-ul cererilor: vede fiecare cerere la intrare și răspunsul ei la ieșire.
app.Use(async (context, next) =>
{
    var watch = System.Diagnostics.Stopwatch.StartNew();
    await next(context);
    Console.WriteLine(
        $"{context.Request.Method} {context.Request.Path} -> {context.Response.StatusCode} ({watch.ElapsedMilliseconds} ms)");
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
