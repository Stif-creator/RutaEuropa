using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;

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

// Registrar el DbContext con SQL Server (cadena "DefaultConnection" de appsettings.json)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Guardado de documentos subidos (App_Data/uploads, fuera de wwwroot). Una sola instancia para toda la app.
builder.Services.AddSingleton<RutaEuropa.Services.DocumentStorage>();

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
