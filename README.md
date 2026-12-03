# ✈ Ruta Europa

Sistema web que orienta a **ciudadanos bolivianos que quieren estudiar inglés en Irlanda**: cuánto cuesta el viaje (separando lo que se **paga** de los **fondos que hay que demostrar**), qué documentos preparar y en qué orden, con un **chat grupal con los asesores** de la agencia.

> ⚠ Plataforma **informativa**: no garantiza visas ni resultados migratorios. Los montos y requisitos de ejemplo están marcados **"EJEMPLO – SIN VERIFICAR"**.

Proyecto académico de Ingeniería de Sistemas (2º año) — **Stif Lazo Barreto** y **Franz Villaroel Jattaco** — entrega: 8 de diciembre de 2026.

## Funcionalidades
| Rol | Qué puede hacer |
|---|---|
| **Estudiante** | Registro (solo mayores de 18), perfil con prefijo telefónico y bandera, calculadora de presupuesto (pagos y fondos por separado, equivalente en Bs. con el **dólar paralelo en tiempo real**), plan de viaje con **subida de documentos** (PDF/JPG/PNG) revisados por el asesor, **chat grupal** con los asesores, avisos, solicitud de contacto |
| **Asesor** | Panel de pendientes, entrar/salir de **turno**, chat grupal con los estudiantes (todos ven el historial y quién respondió), aprobar o rechazar documentos con mensaje, solicitudes de contacto |
| **Admin** | Panel general, **auditoría** (filtros + CSV), usuarios y creación de asesores, catálogo (cursos, servicios, costos, requisitos, fuentes oficiales con fecha de verificación), configuración (tipo de cambio automático o manual, semanas mínimas para trabajar) |
| **Todos** | **Inicio de sesión con huella** (WebAuthn / passkeys: huella, rostro, Windows Hello o celular). El Admin y el Asesor deben poner la huella antes de hacer **cambios críticos**, y luego tienen 30 minutos |

## Tecnología
ASP.NET Core **MVC** (.NET 10) con vistas Razor · Entity Framework Core **Code First** · **PostgreSQL en Supabase** (base de datos en la nube, plan gratis) · **Supabase Storage** para los documentos subidos (bucket privado) · autenticación con cookies + `PasswordHasher` · Bootstrap. Sin librerías JavaScript externas. NuGet: `Npgsql.EntityFrameworkCore.PostgreSQL` y `Microsoft.EntityFrameworkCore.Tools`.

## Requisitos
- [.NET SDK 10](https://dotnet.microsoft.com/download)
- Herramienta de migraciones: `dotnet tool install --global dotnet-ef --version 10.0.*`
- Acceso al proyecto **ruta-europa** en [Supabase](https://supabase.com/dashboard) (o un proyecto propio gratis) e internet
- Un bucket **privado** llamado `documentos` en Supabase → Storage

## Cómo ejecutarlo
Las claves **no** están en el repositorio (es público). Cada integrante las guarda una sola vez en su PC con `dotnet user-secrets`:

```powershell
git clone https://github.com/Stif-creator/RutaEuropa.git
cd RutaEuropa\RutaEuropa
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=aws-1-us-west-2.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.<ref-del-proyecto>;Password=<contraseña-de-la-BD>;SSL Mode=Require"
dotnet user-secrets set "Supabase:Url" "https://<ref-del-proyecto>.supabase.co"
dotnet user-secrets set "Supabase:ServiceRoleKey" "<secret key sb_secret_... o service_role>"
dotnet ef database update
dotnet run --launch-profile http
```
- Los datos de conexión están en Supabase → **Connect** → *Direct* → **Session pooler**; la llave en **Project Settings → API Keys** (la *secret*, nunca la *publishable/anon*). La contraseña de la BD se cambia en **Project Settings → Database**.
- `dotnet ef database update` solo hace falta la primera vez (crea las tablas). Si la base ya existe en Supabase, todos los integrantes comparten los mismos datos.
- Abrir **http://localhost:5073**. Al arrancar, el *seeder* carga los roles, los usuarios demo y el catálogo de ejemplo (sin duplicar). En Visual Studio: abrir `RutaEuropa.slnx` y pulsar ▶ (perfil `http`); usa los mismos *user-secrets*.
- Si `Supabase:Url`/`ServiceRoleKey` no están configurados, los documentos se guardan en el disco (`App_Data/uploads`) como respaldo.

## Huella desde el celular (Dev Tunnels)
La huella (WebAuthn) solo funciona con **https** o en `localhost`. Para usarla desde el celular:
1. Visual Studio → flechita ▾ junto a ▶ → **Dev Tunnels → Crear un túnel…** → tipo **Persistente**, acceso **Público** (inicias sesión con tu cuenta Microsoft/GitHub). Deja el túnel marcado como activo.
2. ▶ → copia la dirección `https://xxxx.devtunnels.ms` y ábrela en el celular (la primera vez, **Continuar** en el aviso de Microsoft).
3. Entra con correo + contraseña → **Seguridad** → **"En este dispositivo"** → huella. Desde entonces: correo → huella.

Notas: cada huella queda ligada a la dirección donde se registró (por eso túnel *persistente*). El **QR** ("Con mi celular") necesita **Bluetooth** en la PC; *Seguridad* avisa si la PC no lo tiene o si no hay Windows Hello.

## Usuarios demo (SOLO DESARROLLO)
| Rol | Correo | Contraseña |
|---|---|---|
| Admin | `admin@rutaeuropa.test` | `Admin123!` |
| Asesora (en turno) | `asesor@rutaeuropa.test` | `Asesor123!` |
| Asesor (en turno) | `asesor2@rutaeuropa.test` | `Asesor123!` |
| Asesora (fuera de turno) | `asesor3@rutaeuropa.test` | `Asesor123!` |
| Estudiante | `estudiante@rutaeuropa.test` | `Estudiante123!` |
| Estudiante (Lucía: rechazo previo, planea trabajar) | `estudiante2@rutaeuropa.test` | `Estudiante123!` |

> La huella se registra en **Seguridad** (menú del usuario). Hasta registrar una, el Admin y el Asesor confirman los cambios críticos con su contraseña.

## Estructura
```
RutaEuropa.slnx
RutaEuropa/                 Proyecto web
  Controllers/              Un controlador por módulo (Access, Profile, Budget, Checklist, Chat, Reviews, Admin, Security…)
  Models/                   Entidades (tablas), Enums y ViewModels
  Data/                     AppDbContext (Fluent API) y DbSeeder (datos demo idempotentes)
  Services/                 Lógica simple: BudgetCalculator, RequirementEngine, DocumentStorage, ExchangeRateService,
                            WebAuthnService, StepUp, Auditor, Notifier…
  Filters/                  [RequireRecentVerification] (huella en los últimos 30 min)
  ViewComponents/           Campanita de avisos
  Views/                    Pantallas Razor (.cshtml)
  Migrations/               Historial de cambios de la base de datos
  wwwroot/                  CSS, JS (webauthn.js) y Bootstrap
docs/
  BITACORA_DESARROLLO.md    Bitácora técnica completa (alcance, modelo, sprints, pruebas)
  EXPLICACION_PARA_CLASE.md Explicación simple de cada sprint para exponer
  GUION_PRESENTACION.md     Guion de la demo, preguntas probables y reparto
referencia/appMvcEf/        Proyecto de clase usado como referencia (solo lectura)
```

## Fuentes externas del tipo de cambio
- Dólar paralelo: mercado P2P de Binance (USDT/BOB) vía la API pública de [CriptoYa](https://criptoya.com) (respaldo: Binance P2P directo).
- EUR → USD: Banco Central Europeo vía [Frankfurter](https://frankfurter.dev).
Son referencias del mercado; el cambio real depende de dónde se cambie el dinero.
