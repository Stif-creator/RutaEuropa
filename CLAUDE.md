# CLAUDE.md — Ruta Europa

## Estado actual (actualizar al cerrar cada sprint)
- **Terminados y con commit:** Sprint 0 (`1dcbf8d`), Sprint 1 (`ceb208d`) y Sprint 2 (`45fd7ae`): proyecto base, 14 tablas + seeder, login con cookies y hash, layout por rol, portada, dashboard (con % en 0) y Admin mínimo.
- **Sprint 3 terminado (sin commit todavía, junto con el 4):** Perfil (`ProfileController`, `ProfileViewModel`, `Services/ProfileCompletion.cs`, % real en el dashboard) + Calculadora (`BudgetController`, `Services/BudgetCalculator.cs`, pagos y fondos separados, Save recalcula en el servidor, List con LINQ group by, Details/CSV solo del dueño → 404 si no). Sin migración nueva.
- **Sprint 4 terminado (sin commit todavía, junto con el 3 y el 5):** panel Admin con contadores, CRUD de Courses (patrón base), OfficialSources, AgencyServices, CostItems y Requirements; verificación (fuente + fecha + "Marcar como verificado hoy"); tipo de cambio (`/Admin/Settings`) y usuarios (`/Admin/Users`, desactivar/reactivar). Borrado: curso/requisito en uso → desactivar; fuente en uso → bloquear; costo/servicio → desactivar (recomendado) o borrar. CSV del presupuesto en formato horizontal.
- **Cultura:** `Program.cs` usa es-BO con PUNTO decimal (`UseRequestLocalization`) y mensajes de binding en español. Los montos se ven `12,280.00`; el CSV usa coma (Excel en español).
- **Sprint 5 terminado (sin commit todavía):** `Services/RequirementEngine.cs` (reglas + `ChecklistSnapshot` compartido), `ChecklistController` (pestañas, Toggle valida que el requisito aplique), `DocumentsController` (CRUD propio + GenerateSuggested sin duplicar), dashboard con % real. **Rediseño visual** según la imagen del usuario: barra lateral azul marino (offcanvas-lg en celular), barra superior con avatar, banner con SVG propio (`_HeroArt`), íconos SVG en `_Icon.cshtml` (sin librerías), `_ProgressRing` (CSS), `site.css` reescrito; títulos con clase `page-title`.
- **Sprint 6 terminado (sin commit todavía):** `AdvisorRequestsController` (Create con precarga + "Mis solicitudes"; Index/MarkAttended solo Admin), dashboard final, errores amigables (`UseStatusCodePagesWithReExecute` → `/Home/Status?code=`), Admin en `/Dashboard` → `/Admin`, `AutoValidateAntiforgeryTokenAttribute` global, `OnValidatePrincipal` revoca sesiones de cuentas inactivas, seeder con Lucía Demo (`estudiante2@rutaeuropa.test`, 16 años, con rechazo) + solicitud de ejemplo. Tabla de seguridad por controlador en la bitácora.
- **Mejoras del equipo (30-nov), plan aprobado en 4 bloques:** commit de seguridad `60f205b` (Sprints 3–6). **Bloque 1 terminado:** prefijo con bandera (`PhonePrefix`, migración `AddPhonePrefix`, `_Flag.cshtml` en SVG), solo mayores de 18 (registro + perfil; requisito de menores desactivado; Lucía ahora tiene 22 y planea trabajar con 12 semanas), "Fecha en que quieres empezar tu curso", `MinWeeksForWorkPermission` (AppSetting, EJEMPLO 25) con aviso en perfil y calculadora, ventana de confirmación al salir. **Bloque 2 terminado:** "Plan de viaje y documentos" unificado (`/Checklist`): cada requisito se cumple subiendo PDF/JPG/PNG ≤5 MB (`Services/DocumentStorage.cs`, firma de bytes, `App_Data/uploads/{UserId}/` fuera de wwwroot, en .gitignore); estados `ReviewStatus` (Falta subir/En revisión/Aprobado/Rechazado) en `UserRequirementProgress` (migración `AddDocumentReview`, resetea checks sin documento); `ReviewsController` (`/Reviews`, solo Admin: aprobar, rechazar con mensaje obligatorio); `/Documents` solo redirige; tabla `UserDocuments` en desuso. **Bloque 3 terminado (bloques 1–3 en commit `e5abae8`):** chat (`ChatController`: `/Chat` estudiante, `/Chat/Inbox` y `/Chat/Conversation/{id}` Admin, `/Chat/Poll?afterId=` JSON cada 5 s; tabla `AdvisorMessages`), notificaciones (tabla `Notifications`, `Services/Notifier.cs` Add/AddOnce, `NotificationsController`, campanita `ViewComponents/NotificationBellViewComponent.cs`); avisos al aprobar/rechazar documento, respuesta del asesor y semanas bajas; migración `AddChatAndNotifications`; seeder con conversación de ejemplo. **Bloque 4 terminado (sin commit), cambiado por el equipo:** rol nuevo `Advisor` (asesor: `/Advisor`, chat, `/Reviews`, solicitudes); el Admin ya NO atiende estudiantes: panel general (`/Admin`), auditoría (`/Admin/Audit` + `AuditCsv`, tabla `AuditLogs`, `Services/Auditor.cs`, migración `AddAuditLogs`), crear asesores (`/Admin/CreateAdvisor`), catálogo y configuración. Pantallas del estudiante con `Roles = "Student"`. Avisos a todos los asesores (`Notifier.AddForAdvisors`). Biometría = trabajo futuro.
- **Bloque 5 terminado (2-dic, sin commit):** tipo de cambio en tiempo real (`Services/ExchangeRateService.cs`: Binance P2P vía CriptoYa → respaldo Binance directo, × EUR/USD de Frankfurter/BCE, caché 10 min, modo auto/manual en Configuración); chat grupal con turnos (`User.IsOnDuty`, `/Advisor/ToggleDuty`, avisos a asesores en turno, 3 asesores demo); biometría WebAuthn sin NuGet (`Services/WebAuthnService.cs`, `UserCredentials`, `SecurityController`, `wwwroot/js/webauthn.js`, login "Entrar con huella") + verificación de 30 min (`Services/StepUp.cs`, filtro `[RequireRecentVerification]` en catálogo, Configuración, Usuarios, CreateAdvisor, ToggleUserActive, AuditCsv y Reviews; respaldo con contraseña solo si no hay huella). Migración `AddOnDutyAndPasskeys`. Lector simulado de pruebas: `dotnet run emu.cs` (scratchpad).
- **Sprint 7 terminado:** matriz T01–T51 (51/51) + biometría 30/30 en la bitácora. Pendiente manual: otro navegador (R02) y huella real (R03).
- **Sprint 8 terminado salvo la verificación desde cero:** README.md, docs/GUION_PRESENTACION.md, bitácora y explicación completas; pandoc no instalado. **Falta (requiere confirmación del usuario):** `dotnet ef database drop` → `update` → `run` (además limpia los datos de prueba que quedaron en la BD local).
- **Migración a Supabase terminada (3-dic, sin commit):** PostgreSQL en Supabase (proyecto `ruta-europa`, ref `gwnpkataqskvlyqyzwrj`, Session pooler `aws-1-us-west-2.pooler.supabase.com:5432`, usuario `postgres.gwnpkataqskvlyqyzwrj`) con `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4; una sola migración `InitialCreatePostgres` (incluye `REVOKE` a `anon`/`authenticated`); PDFs en Supabase Storage (bucket privado `documentos`, `Services/DocumentStorage.cs` con HttpClient; respaldo en disco si no hay llaves). Secretos SOLO en `dotnet user-secrets` (`ConnectionStrings:DefaultConnection`, `Supabase:Url`, `Supabase:ServiceRoleKey`); el asistente nunca ve ni escribe sus valores. La BD de Supabase tiene datos de las pruebas automáticas (usuarios `s7…@rutaeuropa.test`).
- **Login estilo Teams terminado (3-dic, sin commit; el usuario probó la migración a Supabase):** paso 1 correo (`POST /Access/LoginEmail`), paso 2 huella primero (se abre sola) o "Usar mi contraseña en su lugar"; correo inexistente = cuenta sin huella. Registro de huella en *Seguridad* con dos modos: `device` (platform) y `phone` (cross-platform + `hints: ["hybrid"]` → QR del celular; la passkey queda en Google/Apple). Invitación "Activar huella / Ahora no" tras entrar con contraseña. `emu.cs` 40/40 y limpia sus huellas de prueba al final. Pendiente manual: QR con celular real.
- **Nota del entorno:** ya no hay LocalDB: `dotnet ef`/`dotnet run` pueden ejecutarse desde la consola del asistente (necesitan internet y los user-secrets del usuario).
- **Repositorio en GitHub:** https://github.com/Stif-creator/RutaEuropa (**público**, rama `master`, remoto `origin`). Hacer `git push` solo cuando el usuario lo pida. En otra PC: `git clone` de ese repo en vez de pasar zips.
- **Al empezar en una PC nueva:** `dotnet tool install --global dotnet-ef --version 10.0.*` → los 3 `dotnet user-secrets set` del README (en `RutaEuropa/`) → ejecutar. La BD ya está en Supabase (compartida); `database update` solo si está vacía.
- **Usuarios demo (SOLO DESARROLLO):** `admin@rutaeuropa.test` / `Admin123!` · `estudiante@rutaeuropa.test` / `Estudiante123!` · `estudiante2@rutaeuropa.test` / `Estudiante123!` (Lucía, 22 años, con rechazo y planea trabajar) · `asesor@rutaeuropa.test` / `Asesor123!` (Asesora Demo).
- **Antes de cerrar un sprint:** compilar también en la carpeta REAL (`dotnet build` sin `-o`) cuando VS no tenga la app abierta; si VS compila con errores, ejecuta la versión vieja sin avisar claramente (pasó en el Sprint 6 por un "." suelto en `BudgetEstimate.cs`).
- **Si VS tiene la app abierta y hay migración:** `dotnet ef migrations add X --configuration Release` y `dotnet ef database update --configuration Release` (Release no choca con bin\Debug bloqueado).
- **Avisos:** si VS tiene la app abierta, compilar con `-o <scratchpad>\build` y probar en el puerto 5080 (script `run5080.ps1` en el scratchpad). El usuario pidió **no preguntar por el commit** hasta que escriba "probado" o "continuar".
- **Otros documentos:** `docs/BITACORA_DESARROLLO.md` (técnico) y `docs/EXPLICACION_PARA_CLASE.md` (explicación simple); ambos se actualizan al cerrar cada sprint.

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
- PostgreSQL en **Supabase** (antes SQL Server LocalDB) + EF Core **Code First** (migraciones por CLI: `dotnet ef migrations add X`, `dotnet ef database update`).
- NuGet permitidos: `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.x (aprobado al elegir Supabase), `Microsoft.EntityFrameworkCore.Tools` (10.0.x). SqlServer y Pkcs ya no se usan. QuestPDF solo si el usuario lo pide (Sprint 3).
- Auth: cookies + tablas propias `Users`/`Rols` (NO Identity). Hash con `PasswordHasher<User>`. `[ValidateAntiForgeryToken]` en todo POST. Claims: NameIdentifier (UserId real), Name, Email, Role. `[Authorize]` / `[Authorize(Roles="Admin")]`.
- Roles: **Admin, Advisor y Student** (Advisor agregado en el bloque 4 a pedido del equipo). Registro público = Student. Admin y Asesora demo por seeder; los asesores los crea el Admin. Cada rol ve solo lo suyo.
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
5. **Verificación obligatoria antes de cerrar** (mostrar salidas):
   a) `dotnet build` con 0 errores y 0 advertencias (si un `RutaEuropa.exe` bloquea el build, revisar si es una depuración colgada de VS; compilar con `--configuration Release` o `-o <scratchpad>`).
   b) Arrancar con el perfil `http` (`dotnet run --launch-profile http`): debe responder en http://localhost:5073 y el login debe funcionar.
   c) Contar usuarios en Supabase (Table Editor, o un script con Npgsql que lea la cadena de los user-secrets sin mostrarla).
   d) Detener la app. Nunca borrar ni recrear la base de Supabase sin confirmación.
6. Resumen ≤10 líneas + lista corta **"Pruebas que debo hacer yo"** desde Visual Studio + mensaje de commit propuesto.
7. **No preguntar por el commit** hasta que el usuario escriba "probado" o "continuar".
8. Escribir: "Sprint N terminado. Escribe continuar para el Sprint N+1 o dime qué cambiar." y DETENERSE.

## Documentación
- Bitácora técnica (documento vivo): `docs/BITACORA_DESARROLLO.md` (plantilla fija por sprint: objetivo, qué se hizo, archivos, comandos, decisiones, cómo comprobar, errores, pendientes).
- Documento para exponer: `docs/EXPLICACION_PARA_CLASE.md`, lenguaje MUY simple con analogías. Plantilla fija por sprint: 1) Qué construimos (≤2 frases) 2) Analogía 3) Cómo explicarlo en 1 minuto 4) Qué mostrar en vivo 5) Palabras clave (≤6) 6) 3 preguntas probables con respuesta corta (siempre una "¿por qué así y no de otra forma?"). Si hay pandoc, generar también el .docx.
- Contexto: `docs/contexto/*`. Proyecto de clase (solo lectura): `referencia/appMvcEf/`.
- Especificación completa original: `SUPERPROMPT_Claude_Code_RutaEuropa.md`.
