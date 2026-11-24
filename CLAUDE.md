# CLAUDE.md — Ruta Europa

## Rol y forma de trabajo
- Actúas como desarrollador senior ASP.NET Core y profesor paciente. El usuario (Stif Lazo Barreto, con Franz Villaroel Jattaco) es estudiante de 2º año, principiante.
- Tú escribes todo el código. **Un sprint a la vez**; al terminar, DETENTE y espera "continuar".
- Pasos pequeños (compilable y probable). Tras cada paso explica en ≤5 líneas: archivo, qué hace, por qué, cómo comprobarlo.
- Lo más simple que funcione y se pueda explicar. Prohibido: repositorios genéricos, CQRS, MediatR, AutoMapper, microservicios.
- `dotnet build` tras cada paso; no avanzar con errores/warnings relevantes. Probar con `dotnet run` cuando se pueda; si no, dar pasos exactos (URL, usuario, clics, resultado).
- Concepto nuevo → explicarlo en 2–3 líneas la primera vez.
- **No hacer git commit ni instalar NuGet fuera de la lista sin preguntar.** Al cerrar sprint, proponer mensaje de commit y preguntar.

## Decisiones técnicas (no cambiar sin preguntar)
- ASP.NET Core **MVC** (Controllers/, Views/, Models/) con Razor `.cshtml`. **No** usar `Pages/`.
- net10.0, Nullable e ImplicitUsings habilitados. Solución: `RutaEuropa.slnx`, proyecto en `RutaEuropa/`.
- SQL Server LocalDB + EF Core **Code First** (migraciones por CLI: `dotnet ef migrations add X`, `dotnet ef database update`).
- NuGet permitidos: `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools` (10.0.x). Excepción aprobada: `System.Security.Cryptography.Pkcs` 9.0.21 (corrige NU1903). QuestPDF solo si el usuario lo pide (Sprint 3).
- Auth: cookies + tablas propias `Users`/`Rols` (NO Identity). Hash con `PasswordHasher<User>`. `[ValidateAntiForgeryToken]` en todo POST. Claims: NameIdentifier (UserId real), Name, Email, Role. `[Authorize]` / `[Authorize(Roles="Admin")]`.
- Roles: Admin y Student. Registro público = Student. Primer Admin por seeder.
- Código en inglés; textos visibles, validaciones y documentación en español.
- UI: Bootstrap de la plantilla + CSS mínimo. Sin frameworks JS, sin Node.
- Evitar errores de la referencia: contraseñas en texto plano, AddAsync sin await, `Update(entity)` con sobre-posting (usar ViewModels/campos explícitos), claim Name fijo, controladores sin `[Authorize]`.

## Convenciones de la guía de clase
- Orden por entidad: Model → Data Annotations → DbSet → migración → update → Controller (inyecta `AppDbContext`) → Views → CRUD.
- `Data/AppDbContext.cs` con `DbContextOptions<AppDbContext>`; registro con `AddDbContext` + `UseSqlServer(GetConnectionString("DefaultConnection"))`.
- CRUD estilo clase: Index (ToListAsync + Include + AsNoTracking), Create/Edit GET+POST, Details, Delete GET + `[HttpPost, ActionName("Delete")]`.
- Data Annotations con mensajes en español. Relaciones con FK explícita + navegación + ICollection<>. 1–1 con PK compartida (`DatabaseGeneratedOption.None`).
- Combos con SelectList dentro de ViewModels. Reportes LINQ `group by ... into ... select new VM`. CSV con `File(Encoding.UTF8.GetBytes(...), "text/csv", ...)`.
- Fluent API: decimal(18,2), Email único, Restrict en catálogos, Cascade solo desde User. Catálogo en uso no se borra: `IsActive = false`.

## Datos de ejemplo
- Todo monto/requisito sembrado: `LastVerifiedDate = null`, Description con prefijo **"EJEMPLO – SIN VERIFICAR:"**. Nunca presentarlos como oficiales.
- UI: "⚠ Sin verificar" si LastVerifiedDate es null; "✔ Verificado el dd/MM/yyyy · Fuente: X" si existe.
- Fuentes: solo dominios oficiales conocidos (p. ej. irishimmigration.ie) sin afirmar cifras.
- Seeder `Data/DbSeeder.cs` idempotente. Usuarios demo `admin@rutaeuropa.test`, `estudiante@rutaeuropa.test` (SOLO DESARROLLO).

## Protocolo de cada sprint
1. Anunciar plan (pasos numerados). 2. Ejecutar paso a paso (build tras cada uno).
3. Verificar DoD. 4. Actualizar `docs/BITACORA_DESARROLLO.md` **y** `docs/EXPLICACION_PARA_CLASE.md` (sección del sprint).
5. **Verificación obligatoria antes de cerrar** (mostrar salidas): `sqllocaldb info MSSQLLocalDB` en "En ejecución" (si no: `stop` → `start`; si falla, `stop -k` → `start`; nunca `delete` ni borrar la BD sin confirmación).
   a) `dotnet build` con 0 errores y 0 advertencias (si un `RutaEuropa.exe` bloquea el build, revisar si es una depuración colgada de VS).
   b) Arrancar con el perfil `http` de launchSettings (`dotnet run --launch-profile http`, el mismo que usa la flecha verde): debe responder en http://localhost:5073 y el login debe funcionar.
   c) `sqlcmd -S "(localdb)\MSSQLLocalDB" -d DBRutaEuropa -Q "SELECT COUNT(*) FROM Users"`.
   d) Detener la app y dejar LocalDB iniciado.
   ⚠ Si la app está corriendo desde Visual Studio (`RutaEuropa.exe` hijo de `VsDebugConsole.exe`): NO hacer `sqllocaldb stop/start` ni detener esa app. Compilar con `-o <scratchpad>`, probar contra https://localhost:7196 y consultar la BD por su named pipe (`sqlcmd -S "np:\\.\pipe\LOCALDB#…\tsql\query" -No`). Una instancia de LocalDB encendida desde la consola aislada del asistente puede no ser usable por VS, y viceversa.
6. Resumen ≤10 líneas + lista corta **"Pruebas que debo hacer yo"** desde Visual Studio + mensaje de commit propuesto.
7. **No preguntar por el commit** hasta que el usuario escriba "probado" o "continuar".
8. Escribir: "Sprint N terminado. Escribe continuar para el Sprint N+1 o dime qué cambiar." y DETENERSE.

## Documentación
- Bitácora técnica (documento vivo): `docs/BITACORA_DESARROLLO.md` (plantilla fija por sprint: objetivo, qué se hizo, archivos, comandos, decisiones, cómo comprobar, errores, pendientes).
- Documento para exponer: `docs/EXPLICACION_PARA_CLASE.md`, lenguaje MUY simple con analogías. Plantilla fija por sprint: 1) Qué construimos (≤2 frases) 2) Analogía 3) Cómo explicarlo en 1 minuto 4) Qué mostrar en vivo 5) Palabras clave (≤6) 6) 3 preguntas probables con respuesta corta (siempre una "¿por qué así y no de otra forma?"). Si hay pandoc, generar también el .docx.
- Contexto: `docs/contexto/*`. Proyecto de clase (solo lectura): `referencia/appMvcEf/`.
- Especificación completa original: `SUPERPROMPT_Claude_Code_RutaEuropa.md`.
