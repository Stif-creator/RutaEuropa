using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;

// PostgreSQL (Supabase): el proyecto usa DateTime.Now (hora local) en todas partes.
// Npgsql, por defecto, exige fechas UTC para las columnas "timestamp with time zone".
// Con este interruptor las fechas se guardan como "timestamp" (sin zona), igual que con SQL Server.
// Tiene que ir ANTES de usar la base de datos.
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// Cultura de la app: español de Bolivia (fechas dd/MM/yyyy, nombres de meses en español),
// pero con PUNTO decimal. Así el navegador (jQuery Validate) y el servidor leen igual "200.50";
// con coma decimal, los formularios de precios fallarían o guardarían montos equivocados.
var appCulture = (CultureInfo)CultureInfo.GetCultureInfo("es-BO").Clone();
appCulture.NumberFormat.NumberDecimalSeparator = ".";
appCulture.NumberFormat.NumberGroupSeparator = ",";
appCulture.NumberFormat.CurrencyDecimalSeparator = ".";
appCulture.NumberFormat.CurrencyGroupSeparator = ",";

// Add services to the container.
builder.Services.AddControllersWithViews(options =>
{
    // Mensajes del "model binding" en español (por defecto vienen en inglés).
    var messages = options.ModelBindingMessageProvider;
    messages.SetValueMustBeANumberAccessor(field => $"El campo {field} debe ser un número (usa punto para los decimales).");
    messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"El valor '{value}' no es válido para {field}.");
    messages.SetValueMustNotBeNullAccessor(field => $"El campo {field} es obligatorio.");
    messages.SetMissingBindRequiredValueAccessor(field => $"Falta el valor de {field}.");
    messages.SetValueIsInvalidAccessor(value => $"El valor '{value}' no es válido.");
    messages.SetUnknownValueIsInvalidAccessor(field => $"El valor indicado para {field} no es válido.");
    messages.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"El valor '{value}' no es válido.");
    messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "El valor indicado no es válido.");
    messages.SetNonPropertyValueMustBeANumberAccessor(() => "El campo debe ser un número.");

    // Red de seguridad: TODO POST exige token antiforgery aunque alguien olvide poner
    // [ValidateAntiForgeryToken] en una acción nueva (los GET no se ven afectados).
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

// Registrar el DbContext con PostgreSQL en Supabase (antes: SQL Server LocalDB).
// La cadena "DefaultConnection" NO está en appsettings.json (el repositorio es público):
// cada integrante la guarda en su PC con `dotnet user-secrets` (ver README).
string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException(
        "Falta la cadena de conexión a Supabase. Ejecuta en la carpeta RutaEuropa: " +
        "dotnet user-secrets set \"ConnectionStrings:DefaultConnection\" \"Host=...;Port=5432;Database=postgres;Username=...;Password=...;SSL Mode=Require\" " +
        "(los datos están en Supabase → Connect → Session pooler; ver README).");
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

// Guardado de documentos subidos: Supabase Storage si está configurado; si no, el disco (App_Data/uploads).
builder.Services.AddHttpClient<RutaEuropa.Services.DocumentStorage>();

// Tipo de cambio en tiempo real: HttpClient para consultar las APIs públicas + caché en memoria.
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<RutaEuropa.Services.ExchangeRateService>();

// Verificación biométrica (WebAuthn): guarda los desafíos de un solo uso en la caché en memoria.
builder.Services.AddSingleton<RutaEuropa.Services.WebAuthnService>();

// Autenticación por cookies (como en clase, pero con rutas y expiración propias).
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Access/Login";          // a dónde ir si no hay sesión
        options.LogoutPath = "/Access/Logout";
        options.AccessDeniedPath = "/Access/Denied";  // a dónde ir si no tiene el rol
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
        options.SlidingExpiration = true;             // se renueva mientras el usuario esté activo
        options.Cookie.HttpOnly = true;               // JavaScript no puede leer la cookie

        // En cada petición se revisa que la cuenta siga ACTIVA. Si el Admin la desactivó,
        // la cookie deja de valer al instante (antes duraba hasta 60 minutos más).
        options.Events.OnValidatePrincipal = async context =>
        {
            var idText = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();
            bool isActive = int.TryParse(idText, out int userId)
                && await db.Users.AnyAsync(u => u.UserId == userId && u.IsActive);

            if (!isActive)
            {
                context.RejectPrincipal();   // la petición sigue como "visitante"
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

var app = builder.Build();

// Cargar datos iniciales (roles, usuarios demo y catálogo de EJEMPLO). No duplica si ya existen.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbSeeder.SeedAsync(context);
}

// Túnel de desarrollo (Dev Tunnels de Visual Studio, ngrok…): para abrir la app desde el CELULAR con https.
// El túnel avisa la dirección real (https://xxxx.devtunnels.ms) en las cabeceras X-Forwarded-*; sin esto la app
// creería que es http://localhost y la huella (WebAuthn) rechazaría el origen. Solo en desarrollo.
if (app.Environment.IsDevelopment())
{
    var forwarded = new ForwardedHeadersOptions
    {
        ForwardedHeaders = Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedProto
                         | Microsoft.AspNetCore.HttpOverrides.ForwardedHeaders.XForwardedHost
    };
    forwarded.KnownIPNetworks.Clear();   // el túnel corre en esta misma PC
    forwarded.KnownProxies.Clear();
    app.UseForwardedHeaders(forwarded);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Páginas de error amigables (404, 403, 400…) en lugar de una página en blanco del navegador.
// "ReExecute" muestra /Home/Status?code=404 sin cambiar la URL que escribió el usuario.
app.UseStatusCodePagesWithReExecute("/Home/Status", "?code={0}");

app.UseHttpsRedirection();

// Todas las peticiones usan la cultura definida arriba (no la del navegador ni la de Windows).
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(appCulture),
    SupportedCultures = new[] { appCulture },
    SupportedUICultures = new[] { appCulture }
});

app.UseRouting();

// El orden importa: primero saber QUIÉN es (autenticación), luego QUÉ puede hacer (autorización).
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
