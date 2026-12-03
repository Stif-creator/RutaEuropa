# Ruta Europa — Bitácora de desarrollo

**Sistema web de planificación y acompañamiento para estudiantes bolivianos que desean estudiar inglés en Irlanda**

| | |
|---|---|
| **Equipo** | Stif Lazo Barreto · Franz Villaroel Jattaco |
| **Carrera** | Ingeniería de Sistemas (2º año) |
| **Tecnología** | ASP.NET Core MVC (net10.0) + Razor + Entity Framework Core + PostgreSQL en Supabase (nube) + Supabase Storage |
| **Entrega final** | 8 de diciembre de 2026 |
| **Estado** | ✅ Sprints 0–8 terminados + mejoras del equipo (bloques 1 a 5) · listo para presentar |

> 📌 **Cómo leer esta bitácora:** las Secciones 1 a 4 describen el sistema **como es hoy** (actualizadas el 1-dic tras las mejoras del equipo). La Sección 5 cuenta **cómo se llegó** a eso, sprint por sprint y bloque por bloque, con sus pruebas y errores.

> ⚠ **Aviso legal:** Ruta Europa es una plataforma **informativa**. No garantiza la obtención de visas ni resultados migratorios. Toda la información debe verificarse en fuentes oficiales.

---

## Índice

1. [Sección 1 – Alcance y requisitos](#sección-1--alcance-y-requisitos)
2. [Sección 2 – Decisiones técnicas](#sección-2--decisiones-técnicas)
3. [Sección 3 – Modelo de datos](#sección-3--modelo-de-datos)
4. [Sección 4 – Prototipos de interfaz](#sección-4--prototipos-de-interfaz)
5. [Sección 5 – Sprints](#sección-5--sprints)
   - [Sprint 0 — Definición del alcance y arranque](#sprint-0--definición-del-alcance-y-requisitos--arranque-del-proyecto)
   - [Sprint 1 — Base de datos y modelos + prototipos](#sprint-1--base-de-datos-y-modelos--prototipos-de-interfaz)
   - [Sprint 2 — Autenticación, layout y dashboard](#sprint-2--configuración-y-autenticación--layout-navegación-y-dashboard)
   - [Sprint 3 — Perfil y calculadora de presupuesto](#sprint-3--perfil-y-personalización--calculadora-de-presupuesto)
   - [Sprint 4 — Panel administrativo y CRUD](#sprint-4--panel-administrativo-y-crud)
   - [Sprint 5 — Checklist, documentos y rediseño](#sprint-5--checklist-y-documentos--lógica-de-requisitos--rediseño-visual)
   - [Sprint 6 — Integración de módulos](#sprint-6--integración-de-módulos)
   - [Mejoras del equipo — Bloque 1](#mejoras-del-equipo--bloque-1-correcciones-del-perfil-y-confirmación-al-salir)
   - [Mejoras del equipo — Bloque 2](#mejoras-del-equipo--bloque-2-plan-de-viaje-y-documentos-en-uno-con-revisión-del-asesor)
   - [Mejoras del equipo — Bloque 3](#mejoras-del-equipo--bloque-3-chat-con-el-asesor-y-notificaciones)
   - [Mejoras del equipo — Bloque 4](#mejoras-del-equipo--bloque-4-rol-asesor-panel-general-del-admin-y-auditoría)
   - [Mejoras del equipo — Bloque 5](#mejoras-del-equipo--bloque-5-tipo-de-cambio-en-tiempo-real-chat-grupal-de-asesores-y-verificación-biométrica)
   - [Sprint 7 — Pruebas funcionales](#sprint-7--pruebas-funcionales)
   - [Sprint 8 — Correcciones, documentación y presentación](#sprint-8--correcciones-documentación-y-presentación)
   - [Migración a la nube — Supabase](#migración-a-la-nube--postgresql-en-supabase--supabase-storage)
   - [Mejora — Login en dos pasos (estilo Teams)](#mejora--inicio-de-sesión-en-dos-pasos-con-huella-o-contraseña-estilo-teams)
6. [Anexos](#anexos)

---

## Sección 1 – Alcance y requisitos

### 1.1 Problema
La información sobre requisitos migratorios, costos y trámites para estudiar inglés en Irlanda está dispersa entre instituciones, escuelas y agencias, y a veces está desactualizada o no corresponde a la nacionalidad boliviana. El estudiante no sabe:
- cuánto costará su proyecto de viaje,
- qué montos son **pagos** y cuáles son **fondos que debe tener/demostrar**,
- qué documentos necesita y en qué orden.

### 1.2 Alcance inicial
- **Origen → destino:** Bolivia → Irlanda.
- **Tipo de viaje:** estudios de inglés.
- Plataforma web de una agencia que orienta y acompaña al estudiante.

### 1.3 Roles

| Rol | Quién es | Qué puede hacer |
|---|---|---|
| **Visitante** | Persona sin sesión | Ver la portada y el aviso legal, registrarse, iniciar sesión |
| **Student** (estudiante) | Usuario registrado (el registro público siempre crea Student; debe ser **mayor de 18**) | Perfil, calculadora y presupuestos, **plan de viaje y documentos** (subir PDF/JPG/PNG), **chat con su asesor**, solicitudes de contacto, avisos |
| **Advisor** (asesor) | Personal de la agencia que atiende a los estudiantes (cuentas creadas por el Admin) | Su panel de pendientes, **chat con estudiantes**, **revisar documentos** (aprobar / rechazar con mensaje), **solicitudes de contacto** |
| **Admin** (administrador) | Personal que administra el sistema (el primero lo crea el seeder) | **Panel general** (números de todo el sistema), **auditoría**, usuarios y **crear asesores**, catálogo (cursos, servicios, costos, requisitos, fuentes oficiales), configuración (tipo de cambio, semanas mínimas para trabajar) |

**Regla:** cada rol ve solo lo suyo (`[Authorize(Roles = ...)]` en cada controlador). El Admin **no** lee chats ni documentos de los estudiantes: supervisa con números y con la auditoría. *(El rol Asesor se agregó en el bloque 4; antes el Admin hacía ese trabajo.)*

### 1.4 Requisitos funcionales (RF)

| ID | Requisito | Rol | Dónde |
|---|---|---|---|
| RF-01 | Registro con nombre, email (único), **fecha de nacimiento (mayor de 18)** y contraseña con confirmación. Crea un Student con su perfil. | Visitante | Sprint 2 · Bloque 1 |
| RF-02 | Inicio y cierre de sesión (**con confirmación al salir**). Mensaje genérico ante credenciales inválidas. Cada rol entra a su propia pantalla de inicio. | Todos | Sprint 2 · Bloques 1 y 4 |
| RF-03 | Ver y editar el perfil: **teléfono con prefijo de país (lista con banderas)**, fecha de nacimiento (≥ 18), ciudad, ocupación, **fecha en que quiere empezar el curso**, semanas, curso preferido, rechazo de visa previo, si planea trabajar. | Student | Sprint 3 · Bloque 1 |
| RF-04 | Dashboard con % de perfil, % de requisitos **aprobados**, último presupuesto, estado de los documentos y accesos rápidos. | Student | Sprints 2–6 · Bloque 2 |
| RF-05 | Calculadora: curso, semanas, servicios y costos opcionales. **Dos bloques separados**: "Lo que pagarás" (Pagos) y "Lo que debes tener disponible/demostrar" (Fondos). **Nunca se suman en un solo total.** Equivalente en Bs. si hay tipo de cambio. | Student | Sprint 3 |
| RF-06 | Guardar presupuestos como "foto", listarlos, ver detalle y exportar a CSV. Un usuario solo ve los suyos. | Student | Sprint 3 |
| RF-07 | **Plan de viaje y documentos** (un solo módulo): requisitos según el perfil, en dos pestañas (Antes del viaje / Después de llegar). Cada requisito se cumple **subiendo su documento** (PDF, JPG o PNG ≤ 5 MB), que queda **En revisión** hasta que el asesor lo aprueba o lo rechaza con un mensaje. | Student | Sprint 5 · Bloque 2 |
| RF-08 | **Revisión de documentos:** el asesor abre el archivo y lo **aprueba** (cuenta como cumplido) o lo **rechaza con un mensaje obligatorio**; el estudiante puede volver a subirlo. | Advisor | Bloques 2 y 4 |
| RF-09 | Panel administrativo: CRUD de cursos, servicios, costos, requisitos y fuentes oficiales, con **fuente oficial y fecha de verificación**. | Admin | Sprint 4 |
| RF-10 | Los registros del catálogo en uso no se borran: se desactivan (`IsActive = false`). | Admin | Sprint 4 |
| RF-11 | Configuración: tipo de cambio EUR→BOB y **semanas mínimas para poder trabajar** (EJEMPLO – SIN VERIFICAR, con fuente). Usuarios: listar, activar/desactivar y **crear asesores**. | Admin | Sprint 4 · Bloques 1 y 4 |
| RF-12 | **Chat con el asesor:** una conversación por estudiante, con mensajes nuevos que aparecen solos (cada 5 s). El asesor tiene una bandeja con los "sin leer". Además, formulario de **solicitud de contacto** que el asesor marca como atendida. | Student / Advisor | Sprint 6 · Bloques 3 y 4 |
| RF-13 | **Avisos (campanita):** al estudiante cuando el asesor responde, aprueba o rechaza un documento, o si elige pocas semanas queriendo trabajar; a los asesores cuando llega un mensaje, un documento o una solicitud. | Todos con sesión | Bloques 3 y 4 |
| RF-14 | **Aviso de semanas mínimas:** si el estudiante planea trabajar con menos semanas que el mínimo configurado, se le avisa (no se le bloquea) en el perfil y en la calculadora. | Student | Bloque 1 |
| RF-15 | **Panel general del Admin:** estudiantes, asesores, accesos (y fallidos), trabajo de los asesores, catálogo y actividad reciente. | Admin | Bloque 4 |
| RF-16 | **Auditoría:** registro de quién hizo qué y cuándo (accesos, documentos, chat sin el texto, solicitudes, catálogo, configuración, usuarios), con filtros, búsqueda, paginación y exportación CSV. | Admin | Bloque 4 |
| RF-17 | Aviso legal visible en el pie de todas las páginas y destacado en calculadora, plan de viaje y chat. | Todos | Sprint 2 |
| RF-18 | Cada costo y requisito muestra "⚠ Sin verificar" o "✔ Verificado el dd/MM/yyyy · Fuente: X". | Todos | Sprints 3–5 |
| RF-19 | **Tipo de cambio en tiempo real:** equivalente en Bs. con el **dólar paralelo** (Binance P2P) × EUR/USD (Banco Central Europeo), con caché de 10 min y respaldo manual; el Admin elige modo automático o manual. | Todos / Admin | Bloque 5 |
| RF-20 | **Chat grupal con turnos:** el asesor entra/sale de turno; los avisos van a los asesores en turno (o a todos si no hay nadie); el estudiante ve el grupo y quién está en turno; la bandeja muestra "Sin responder" y quién respondió. | Student / Advisor | Bloque 5 |
| RF-21 | **Inicio de sesión con huella** (WebAuthn / passkeys: huella, rostro, Windows Hello o celular); registro y baja de dispositivos en "Seguridad". | Todos | Bloque 5 |
| RF-22 | **Verificación para cambios críticos:** el Admin (catálogo, configuración, usuarios, exportar auditoría) y el Asesor (revisar documentos) deben poner la huella; luego tienen **30 minutos**. Sin huella registrada, se confirma con contraseña. | Admin / Advisor | Bloque 5 |

### 1.5 Requisitos no funcionales (RNF)

| ID | Requisito |
|---|---|
| RNF-01 | **Seguridad:** contraseñas almacenadas con hash (`PasswordHasher<User>`), nunca en texto plano. |
| RNF-02 | **Seguridad:** todos los formularios POST protegidos con token antifalsificación (`[ValidateAntiForgeryToken]`). |
| RNF-03 | **Autorización por roles:** cada controlador declara su rol (`Student`, `Advisor` o `Admin`); cada rol ve solo lo suyo. Ningún usuario accede a datos de otro cambiando un id en la URL (el id sale siempre del claim). |
| RNF-04 | **Integridad:** base de datos relacional con claves foráneas, email único y montos `decimal(18,2)`. |
| RNF-05 | **Usabilidad:** interfaz en español, responsive básico (Bootstrap), mensajes de validación claros. |
| RNF-06 | **Mantenibilidad:** arquitectura MVC simple, como la vista en clase; código en inglés y comentado donde haga falta. |
| RNF-07 | **Veracidad:** los datos de ejemplo se marcan "EJEMPLO – SIN VERIFICAR"; los datos reales los carga el Admin con su fuente y fecha. |
| RNF-09 | **Archivos seguros:** documentos solo PDF/JPG/PNG ≤ 5 MB, revisando la firma del archivo; guardados fuera de `wwwroot` con nombre aleatorio; solo los abren el dueño y el asesor; nunca van al repositorio. |
| RNF-10 | **Privacidad y trazabilidad:** la auditoría no guarda contraseñas ni el texto de los mensajes; el Admin no lee chats ni documentos. |
| RNF-08 | **Portabilidad:** el proyecto se levanta desde cero con `dotnet ef database update` + `dotnet run` (seed automático). |

### 1.6 Casos de uso principales

| CU | Actor | Descripción breve |
|---|---|---|
| CU-01 Registrarse | Visitante | Completa el formulario (mayor de 18) → se crea su cuenta Student → puede iniciar sesión. |
| CU-02 Iniciar sesión | Todos | Ingresa email y contraseña → va a su inicio según el rol (dashboard, panel del asesor o panel general). |
| CU-03 Completar perfil | Student | Llena sus datos (prefijo con bandera, fechas, semanas…) → el sistema personaliza requisitos y avisos. |
| CU-04 Calcular presupuesto | Student | Elige curso, semanas y servicios → ve Pagos y Fondos por separado → lo guarda y exporta. |
| CU-05 Subir documentos | Student | En su plan de viaje sube el documento de cada requisito → queda En revisión. |
| CU-06 Revisar documentos | Advisor | Abre el documento → lo aprueba o lo rechaza con un mensaje → el estudiante recibe el aviso. |
| CU-07 Chatear | Student / Advisor | El estudiante escribe → los asesores reciben el aviso → un asesor responde → la respuesta aparece sola. |
| CU-08 Atender solicitudes | Advisor | Ve las solicitudes de contacto y las marca como atendidas. |
| CU-09 Mantener catálogo | Admin | Crea/edita/desactiva cursos, servicios, costos, requisitos y fuentes; marca la fecha de verificación. |
| CU-10 Supervisar | Admin | Revisa el panel general y la auditoría (filtra, busca, exporta CSV); crea cuentas de asesor. |

### 1.7 Fuera de alcance
- Otros países de destino (solo Irlanda) y otras nacionalidades (solo bolivianos).
- Otros tipos de viaje (trabajo, turismo, universidad): solo estudios de inglés.
- Menores de edad (desde el bloque 1 el sistema es solo para mayores de 18).
- Pagos en línea (la calculadora solo estima; no cobra).
- Realización de trámites reales ante autoridades (solicitud de visa, registro migratorio, etc.).
- Notificaciones por **correo** y app móvil (trabajo futuro).
- Garantía de resultados migratorios o asesoría legal.
- *Antes estaban fuera de alcance y se incorporaron a pedido del equipo:* subida de documentos reales (bloque 2), chat con el asesor y notificaciones dentro de la app (bloque 3), verificación biométrica (bloque 5).

---

## Sección 2 – Decisiones técnicas

### 2.1 ASP.NET Core MVC con vistas Razor
- **Qué es MVC:** patrón que separa la aplicación en **Modelo** (datos y reglas), **Vista** (lo que ve el usuario, archivos `.cshtml`) y **Controlador** (recibe la petición, usa el modelo y elige la vista).
- **Por qué:** es exactamente la arquitectura del proyecto de clase (`referencia/appMvcEf/`), así el equipo puede explicar cada parte.
- **Nota sobre Razor Pages:** el miniperfil del proyecto dice "ASP.NET Core Razor Pages". Se decidió usar **MVC con el motor Razor** (vistas `.cshtml`), que es lo que se vio en clase. Si el docente exige Razor Pages puro, se adaptará.

### 2.2 Base de datos relacional (PostgreSQL en Supabase; antes SQL Server LocalDB) con EF Core Code First
- **Relacional:** los datos están muy conectados (usuario → perfil → progreso → documentos; curso/costo/requisito → fuente oficial). Necesitamos **integridad referencial** (claves foráneas) y consultas agregadas (sumas del presupuesto).
- **LocalDB (Sprints 0–8):** versión ligera de SQL Server que viene con Visual Studio.
- **PostgreSQL en Supabase (desde el 3-dic):** la misma base relacional, pero en la nube y gratis, para que todo el equipo use los mismos datos sin pasar la BD entre PCs. Solo cambió el proveedor de EF Core (ver "Migración a la nube" en la sección 5).
- **Entity Framework Core (EF Core):** es un **ORM**, traduce clases C# a tablas y consultas LINQ a SQL.
- **Code First:** primero escribimos las clases (modelos) y EF genera la base con **migraciones** (archivos que describen cada cambio de la BD, como un "historial de versiones"). No se crean tablas a mano con SQL.

### 2.3 Autenticación por cookies con roles propios y contraseñas con hash
- **Cookies:** al iniciar sesión el servidor entrega una cookie cifrada que identifica al usuario en cada petición. Es lo visto en clase y no requiere ASP.NET Identity (más complejo).
- **Roles propios:** tablas `Users` y `Rols` como en la referencia; roles `Student`, `Advisor` (agregado en el bloque 4) y `Admin`. Cada controlador declara qué rol puede entrar.
- **Hash:** un hash es una transformación de un solo sentido; se guarda el hash de la contraseña, nunca la contraseña. Usamos `PasswordHasher<User>` (incluido en el framework), que además agrega "sal" aleatoria. Si alguien roba la BD, no obtiene las contraseñas.
- **Mejoras sobre la referencia:** hash en vez de texto plano, `[ValidateAntiForgeryToken]` en todos los POST, claim `NameIdentifier` con el UserId real (la referencia usaba `Name = "User"` fijo) y `[Authorize]` en los controladores.

### 2.4 Paquetes y herramientas
| Elemento | Versión | Para qué |
|---|---|---|
| .NET SDK | 10.0.400 | Compilar y ejecutar |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.4 | Proveedor de EF Core para PostgreSQL/Supabase (reemplazó a `Microsoft.EntityFrameworkCore.SqlServer` el 3-dic) |
| Microsoft.EntityFrameworkCore.Tools | 10.0.12 | Soporte de migraciones |
| ~~System.Security.Cryptography.Pkcs~~ | ~~9.0.21~~ | Ya no se usa desde la migración a Supabase (ver 2.4.1) |
| dotnet-ef (herramienta global) | 10.0.15 | Comandos `dotnet ef migrations` / `database update` |
| Bootstrap | el de la plantilla | Estilos y responsive |

#### 2.4.1 Excepción a la lista de NuGet: System.Security.Cryptography.Pkcs 9.0.21
- **Problema:** EF Core SqlServer trae `Microsoft.Data.SqlClient`, y este trae *transitivamente* `System.Security.Cryptography.Pkcs` 9.0.11, que tiene vulnerabilidades conocidas (advertencias NU1902 moderada y NU1903 alta).
- **Solución:** referenciar directamente la versión corregida 9.0.21. Cuando un proyecto referencia un paquete de forma explícita, NuGet usa esa versión en lugar de la transitiva.
- **Por qué es aceptable:** no agrega funcionalidad nueva, solo sube de versión una librería que ya usábamos. Es la misma solución que el proyecto de referencia de clase. El equipo la aprobó el 23-nov-2026.

### 2.5 Convenciones
- Código (clases, propiedades, archivos) en **inglés**; textos visibles, validaciones y documentación en **español**.
- Sin arquitectura sobredimensionada: nada de repositorios genéricos, CQRS, MediatR ni AutoMapper. Lógica de negocio en clases simples dentro de `Services/`.
- Formularios con **ViewModels** (clases hechas solo para una vista) para evitar el *sobre-posting* (que un usuario envíe campos que no debería poder cambiar).

---

## Sección 3 – Modelo de datos

### 3.1 Enumeraciones (se guardan como número entero)
Un **enum** es una lista cerrada de valores con nombre. En la BD se guarda el número; en el código usamos el nombre (más legible y sin errores de escritura).

| Enum | Valores |
|---|---|
| `CostType` | Payment = 1 (Pago) · ProofOfFunds = 2 (Fondos a demostrar) |
| `RequirementStage` | PreTravel = 1 (Antes del viaje) · PostArrival = 2 (Después de llegar) |
| `RequirementCondition` | Always = 0 · OnlyMinors = 1 · OnlyIfPreviousRefusal = 2 · OnlyIfPlansToWork = 3 |
| `DocumentStatus` | Pending = 0 · InProgress = 1 · Ready = 2 *(en desuso desde el bloque 2)* |
| `ReviewStatus` | NotSubmitted = 0 (Falta subir) · Submitted = 1 (En revisión) · Approved = 2 (Aprobado) · Rejected = 3 (Rechazado) |
| `AdvisorRequestStatus` | New = 0 · Attended = 1 |

### 3.2 Entidades (tablas)

| Entidad (tabla) | Campos clave | Relaciones | Al borrar el "padre" |
|---|---|---|---|
| `Rol` (Rols) | RolId, RolName (único) | 1–N con User | Restrict |
| `User` (Users) | UserId, FullName, Email (único), PasswordHash, RolId, CreatedAt, IsActive, **IsOnDuty** (asesor en turno) | N–1 Rol · 1–1 StudentProfile · 1–N UserCredential | — |
| `StudentProfile` | **UserId (PK = FK)**, PhonePrefix, Phone, BirthDate, CityOfResidence, Occupation, DesiredStartDate, CourseWeeks, PreferredCourseId?, HasPreviousVisaRefusal, PlansToWork, Notes | 1–1 User · N–1 Course (opcional) | Cascade desde User · Restrict desde Course |
| `OfficialSource` | OfficialSourceId, Name, Url | 1–N con Course, CostItem, Requirement | — |
| `Course` | CourseId, Name, SchoolName, City, WeeklyHours, WeeklyPriceEur, Description, IsActive, OfficialSourceId?, LastVerifiedDate? | N–1 OfficialSource | Restrict |
| `AgencyService` | AgencyServiceId, Name, Description, PriceEur, IsActive | — | — |
| `CostItem` | CostItemId, Name, Description, AmountEur, CostType, IsPerWeek, IsMandatory, IsActive, OfficialSourceId?, LastVerifiedDate? | N–1 OfficialSource | Restrict |
| `Requirement` | RequirementId, Title, Description, Stage, SortOrder, IsMandatory, Condition, IsActive, OfficialSourceId?, LastVerifiedDate? | N–1 OfficialSource | Restrict |
| `UserRequirementProgress` | **(UserId, RequirementId)** clave compuesta, IsCompleted (= aprobado), CompletedAt?, Status, OriginalFileName, StoredFileName, ContentType, FileSizeBytes, UploadedAt, ReviewedAt, ReviewerName, ReviewNote | N–1 User · N–1 Requirement | Cascade desde User · Restrict desde Requirement |
| `UserDocument` *(en desuso desde el bloque 2)* | UserDocumentId, UserId, RequirementId?, Name, Status, Notes, UpdatedAt | N–1 User · N–1 Requirement (opcional) | Cascade desde User · Restrict desde Requirement |
| `BudgetEstimate` | BudgetEstimateId, UserId, CourseId?, Weeks, TotalPaymentsEur, TotalFundsEur, CreatedAt | N–1 User · N–1 Course (opcional) · 1–N Lines | Cascade desde User · Restrict desde Course |
| `BudgetEstimateLine` | BudgetEstimateLineId, BudgetEstimateId, Concept, AmountEur, CostType | N–1 BudgetEstimate | Cascade desde BudgetEstimate |
| `AdvisorRequest` | AdvisorRequestId, UserId?, FullName, Email, Phone?, Message, Status, CreatedAt | N–1 User (opcional) | SetNull desde User |
| `AdvisorMessage` *(bloque 3)* | AdvisorMessageId, StudentUserId, SenderUserId, IsFromAdvisor, Body, SentAt, ReadAt? | N–1 User (estudiante) · N–1 User (remitente) | Cascade desde estudiante · NoAction desde remitente |
| `Notification` *(bloque 3)* | NotificationId, UserId, Message, Url?, Kind, CreatedAt, IsRead | N–1 User | Cascade desde User |
| `AuditLog` *(bloque 4)* | AuditLogId, CreatedAt, UserId?, UserName, Role, Category, Action | Sin FK (copia del nombre y del rol) | — |
| `UserCredential` *(bloque 5)* | UserCredentialId, UserId, CredentialId (único, bytes), PublicKey (SPKI), Algorithm (-7 ES256 / -257 RS256), SignCount, DeviceName, CreatedAt, LastUsedAt? | N–1 User | Cascade desde User |
| `AppSetting` | **Key (PK, texto)**, Value, UpdatedAt — claves usadas: `EurToBobRate`, `MinWeeksForWorkPermission` | — | — |

Todas las columnas de dinero son `decimal(18,2)` (18 dígitos en total, 2 decimales: exacto, sin errores de redondeo como `float`).

### 3.3 Diagrama entidad–relación

```mermaid
erDiagram
    Rol ||--o{ User : "tiene"
    User ||--o| StudentProfile : "tiene"
    Course |o--o{ StudentProfile : "preferido por"
    User ||--o{ UserRequirementProgress : "avanza"
    Requirement ||--o{ UserRequirementProgress : "se marca en"
    User ||--o{ UserDocument : "registra (en desuso)"
    Requirement |o--o{ UserDocument : "vinculado a (en desuso)"
    User ||--o{ BudgetEstimate : "guarda"
    Course |o--o{ BudgetEstimate : "usado en"
    BudgetEstimate ||--|{ BudgetEstimateLine : "contiene"
    User |o--o{ AdvisorRequest : "envía"
    User ||--o{ AdvisorMessage : "conversación de"
    User ||--o{ AdvisorMessage : "escribe"
    User ||--o{ Notification : "recibe"
    User ||--o{ UserCredential : "registra huella"
    OfficialSource |o--o{ Course : "respalda"
    OfficialSource |o--o{ CostItem : "respalda"
    OfficialSource |o--o{ Requirement : "respalda"

    Rol {
        int RolId PK
        string RolName UK
    }
    User {
        int UserId PK
        string FullName
        string Email UK
        string PasswordHash
        int RolId FK
        datetime CreatedAt
        bool IsActive
    }
    StudentProfile {
        int UserId PK,FK
        string PhonePrefix
        string Phone
        date BirthDate
        int CourseWeeks
        int PreferredCourseId FK
        bool HasPreviousVisaRefusal
        bool PlansToWork
    }
    OfficialSource {
        int OfficialSourceId PK
        string Name
        string Url
    }
    Course {
        int CourseId PK
        string Name
        string SchoolName
        decimal WeeklyPriceEur
        bool IsActive
        int OfficialSourceId FK
        date LastVerifiedDate
    }
    AgencyService {
        int AgencyServiceId PK
        string Name
        decimal PriceEur
        bool IsActive
    }
    CostItem {
        int CostItemId PK
        string Name
        decimal AmountEur
        int CostType
        bool IsPerWeek
        bool IsActive
        int OfficialSourceId FK
        date LastVerifiedDate
    }
    Requirement {
        int RequirementId PK
        string Title
        int Stage
        int SortOrder
        int Condition
        bool IsActive
        int OfficialSourceId FK
        date LastVerifiedDate
    }
    UserRequirementProgress {
        int UserId PK,FK
        int RequirementId PK,FK
        bool IsCompleted
        int Status
        string StoredFileName
        string ReviewNote
        datetime CompletedAt
    }
    UserDocument {
        int UserDocumentId PK
        int UserId FK
        int RequirementId FK
        string Name
        int Status
    }
    BudgetEstimate {
        int BudgetEstimateId PK
        int UserId FK
        int CourseId FK
        int Weeks
        decimal TotalPaymentsEur
        decimal TotalFundsEur
    }
    BudgetEstimateLine {
        int BudgetEstimateLineId PK
        int BudgetEstimateId FK
        string Concept
        decimal AmountEur
        int CostType
    }
    AdvisorRequest {
        int AdvisorRequestId PK
        int UserId FK
        string Email
        string Message
        int Status
    }
    AppSetting {
        string Key PK
        string Value
    }
    AdvisorMessage {
        int AdvisorMessageId PK
        int StudentUserId FK
        int SenderUserId FK
        bool IsFromAdvisor
        string Body
        datetime SentAt
        datetime ReadAt
    }
    Notification {
        int NotificationId PK
        int UserId FK
        string Message
        string Url
        bool IsRead
    }
    AuditLog {
        int AuditLogId PK
        datetime CreatedAt
        int UserId
        string UserName
        string Role
        string Category
        string Action
    }
    UserCredential {
        int UserCredentialId PK
        int UserId FK
        binary CredentialId UK
        binary PublicKey
        int Algorithm
        long SignCount
        string DeviceName
    }
```

*`AuditLog` no tiene relación (FK) con `User` a propósito: guarda una copia del nombre y del rol para que el registro no cambie nunca. En `UserRequirementProgress` también se guardan el archivo subido y la revisión (Status, StoredFileName, ReviewNote…), y en `StudentProfile` el `PhonePrefix`.*

*(Se ve como diagrama en VS Code con la extensión de Mermaid, en GitHub o en mermaid.live.)*

### 3.4 Reglas de integridad
- **Email único** (índice único `IX_Users_Email`): no puede haber dos cuentas con el mismo correo.
- **Restrict en catálogos** (Course, CostItem, Requirement, OfficialSource, Rol): la BD **impide** borrar un registro si otro lo usa. Así no se rompen los perfiles, progresos ni presupuestos de los usuarios.
- **Cascade solo desde User:** si se borra un usuario se borran su perfil, progreso, documentos y presupuestos (son "suyos" y no tienen sentido sin él). Las líneas de presupuesto se borran con su presupuesto.
- **SetNull en AdvisorRequest:** si se borrara un usuario, la solicitud se conserva como historial de la agencia.
- **Desactivar en vez de borrar:** los registros del catálogo tienen `IsActive`. En el panel Admin, "Eliminar" un elemento en uso lo **desactiva** (`IsActive = false`): deja de aparecer para nuevos cálculos, pero los datos históricos siguen intactos. Es más seguro que el borrado físico y permite reactivarlo.
- **Mensajes del chat:** Cascade desde el estudiante dueño de la conversación; **NoAction** desde el remitente (SQL Server no permite dos caminos de borrado en cascada hacia `Users`; además los usuarios nunca se borran, se desactivan).
- **Avisos:** Cascade desde el usuario. **Auditoría:** sin FK, nunca se borra ni se edita desde la app.
- **Documento aprobado = requisito cumplido:** `IsCompleted` solo es `true` cuando `Status = Approved`; un documento aprobado ya no se puede reemplazar.
- **Presupuesto como "foto":** `BudgetEstimateLine` copia concepto y monto en el momento del cálculo; si el Admin cambia un precio después, el presupuesto guardado no cambia.

---

## Sección 4 – Prototipos de interfaz

Wireframes en texto (la estructura de cada pantalla; el diseño visual final usa Bootstrap). Todas las pantallas comparten el **layout**: barra superior con la marca y el menú según rol, y un pie con el aviso legal.

### 4.1 Layout general
```
┌────────────────────────────────────────────────────────────────────┐
│ ✈ Ruta Europa   Dashboard  Perfil  Presupuesto  Checklist          │
│                 Documentos  Contactar asesor   [Panel Admin]*  Salir│
├────────────────────────────────────────────────────────────────────┤
│                                                                    │
│                       ( contenido de la página )                   │
│                                                                    │
├────────────────────────────────────────────────────────────────────┤
│ ⚠ Información orientativa, no garantiza resultados migratorios;    │
│   verifica siempre en fuentes oficiales.          © Ruta Europa     │
└────────────────────────────────────────────────────────────────────┘
 * visible solo para Admin. Visitante ve: Inicio · Entrar · Registrarse
```

### 4.2 Login
```
┌──────────────── Iniciar sesión ────────────────┐
│ Correo electrónico [________________________]  │
│ Contraseña         [________________________]  │
│                                [ Entrar ]      │
│  ⚠ Credenciales inválidas (si falla)            │
│  ¿No tienes cuenta? Regístrate                  │
└─────────────────────────────────────────────────┘
```

### 4.3 Registro
```
┌──────────────── Crear cuenta ──────────────────┐
│ Nombre completo      [______________________]  │
│ Correo electrónico   [______________________]  │
│ Contraseña           [______________________]  │
│ Confirmar contraseña [______________________]  │
│                            [ Registrarme ]     │
│  ¿Ya tienes cuenta? Inicia sesión              │
└────────────────────────────────────────────────┘
```

### 4.4 Dashboard (Student)
```
 Hola, Estudiante Demo 👋
┌──────────────┐ ┌──────────────┐ ┌──────────────────────────────┐
│ Perfil       │ │ Checklist    │ │ Último presupuesto           │
│ ███████░ 70% │ │ ███░░░░ 30%  │ │ Lo que pagarás:   € 9.999,00 │
│ [Completar]  │ │ [Ver]        │ │ Fondos a demostrar: € 4.500  │
└──────────────┘ └──────────────┘ └──────────────────────────────┘
┌──────────────────────────┐ ┌──────────────────────────────────┐
│ Documentos pendientes: 3 │ │ Solicitudes al asesor: 1 (nueva) │
└──────────────────────────┘ └──────────────────────────────────┘
 Accesos rápidos: [Calcular presupuesto] [Checklist] [Contactar asesor]
```

### 4.5 Perfil
```
┌──────────────── Mi perfil ─────────────────────────────────────┐
│ Teléfono [_________]        Fecha de nacimiento [dd/mm/aaaa]   │
│ Ciudad   [_________]        Ocupación          [_________]     │
│ Fecha deseada de inicio [dd/mm/aaaa]   Semanas de curso [25]   │
│ Curso preferido [ Inglés General – Mañana        ▼ ]           │
│ [✓] Tuve un rechazo de visa previo   [ ] Planeo trabajar       │
│ Notas [______________________________________________]         │
│                                   [ Cancelar ] [ Guardar ]     │
└────────────────────────────────────────────────────────────────┘
```

### 4.6 Calculadora de presupuesto
```
┌──────────── Calculadora de presupuesto ─────────────────────────┐
│ Curso [ Inglés General – Mañana ▼ ]     Semanas [ 25 ]          │
│ Servicios de la agencia: [✓] Asesoría  [ ] Alojamiento  [ ] ... │
│ Costos opcionales:       [✓] Transporte local  [ ] Imprevistos  │
│                                              [ Calcular ]       │
└─────────────────────────────────────────────────────────────────┘
┌── 💳 LO QUE PAGARÁS (Pagos) ──────────────────────────────────────┐
│ Concepto                 Monto (EUR)   Estado                     │
│ Curso (25 sem × 200)       5.000,00    ⚠ Sin verificar            │
│ Alojamiento (25 × 250)     6.250,00    ✔ Verificado 01/12/2026 ·  │
│                                          Fuente: gov.ie           │
│ ...                                                               │
│ TOTAL A PAGAR             €  X.XXX,XX                             │
└───────────────────────────────────────────────────────────────────┘
┌── 🏦 LO QUE DEBES TENER DISPONIBLE / DEMOSTRAR (Fondos) ──────────┐
│ Fondos de manutención      4.000,00    ⚠ Sin verificar            │
│ TOTAL FONDOS A DEMOSTRAR  €  X.XXX,XX                             │
│ (No es un pago: es dinero que debes poder demostrar que tienes)   │
└───────────────────────────────────────────────────────────────────┘
 ⚠ Aviso legal ...          [ Guardar presupuesto ] [ Descargar CSV ]
 (Los dos totales NUNCA se suman en uno solo.)
```

### 4.7 Mis presupuestos
```
 Fecha        Curso                    Semanas  Pagos (EUR)  Fondos (EUR)
 23/11/2026   Inglés General – Mañana  25       12.345,00    4.500,00   [Ver] [CSV]
```

### 4.8 Checklist
```
 Progreso global ██████░░░░ 60%
 [ Antes del viaje (4/6) ] [ Después de llegar (1/4) ]   ← pestañas
┌───────────────────────────────────────────────────────────────────┐
│ [✓] 1. Pasaporte vigente                       Obligatorio        │
│        EJEMPLO – SIN VERIFICAR: ...           ⚠ Sin verificar     │
│ [ ] 2. Carta de aceptación de la escuela       Obligatorio        │
│        ...                ✔ Verificado 01/12/2026 · Fuente: ↗     │
└───────────────────────────────────────────────────────────────────┘
 ⚠ Aviso legal ...
```

### 4.9 Documentos
```
 [ + Nuevo documento ]  [ Generar documentos sugeridos desde mi checklist ]
 Documento            Requisito                 Estado       Actualizado  Acciones
 Pasaporte            Pasaporte vigente         ✅ Listo     20/11/2026   Editar | Eliminar
 Extracto bancario    Evidencia de fondos       ⏳ En proceso 22/11/2026   Editar | Eliminar
```

### 4.10 Panel Admin (resumen, listado y formulario)
```
 Panel administrativo
┌─────────┐ ┌─────────┐ ┌──────────┐ ┌────────────┐ ┌──────────┐ ┌───────────┐
│Cursos 3 │ │Servic. 3│ │Costos 8  │ │Requisit. 10│ │Fuentes 2 │ │Solic. 1 🔔│
└─────────┘ └─────────┘ └──────────┘ └────────────┘ └──────────┘ └───────────┘
 Accesos: Tipo de cambio · Usuarios

 Cursos   Filtro: (•) Activos ( ) Inactivos ( ) Todos     [ + Nuevo curso ]
 Nombre            Escuela        €/sem   Verificación           Acciones
 Inglés General    Esc. Ejemplo   200,00  ⚠ Sin verificar        Editar | Detalles | Desactivar

 Formulario de curso
 Nombre [____]  Escuela [____]  Ciudad [____]  Horas/sem [__]  €/sem [____]
 Descripción [__________________]   Activo [✓]
 Fuente oficial [ Irish Immigration Service ▼ ]
 Fecha de verificación [dd/mm/aaaa]  [ Marcar como verificado hoy ]
                                            [ Cancelar ] [ Guardar ]
```

### 4.11 Contactar asesor
```
┌──────────────── Contactar a un asesor ─────────────────┐
│ Nombre   [Estudiante Demo      ]  (precargado)         │
│ Correo   [estudiante@rutaeuropa.test] (precargado)     │
│ Teléfono [____________]                                │
│ Mensaje  [____________________________________]        │
│                                       [ Enviar ]       │
└────────────────────────────────────────────────────────┘
 Admin ve: Fecha | Nombre | Correo | Mensaje | Estado | [Marcar atendida]
```

### 4.12 Pantallas, rutas y roles (estado actual)

*Los wireframes 4.1–4.11 son los prototipos del Sprint 1. La tabla siguiente es la lista **real** de pantallas al 1-dic (después del rediseño visual del Sprint 5 y de los bloques 1–4).*

| Pantalla | Ruta (/Controlador/Acción) | Rol |
|---|---|---|
| Portada, aviso legal, errores | `/Home/Index`, `/Home/Privacy`, `/Home/Status?code=404`, `/Home/Error` | Todos |
| Login / Registro / Acceso denegado | `/Access/Login`, `/Access/Register`, `/Access/Denied` | Visitante / Todos |
| Cerrar sesión (con confirmación) | `/Access/Logout` (POST) | Con sesión |
| Avisos (campanita) | `/Notifications`, `/Notifications/Open/{id}`, `/Notifications/MarkAllRead` (POST) | Con sesión (solo los propios) |
| Dashboard | `/Dashboard` (Admin → `/Admin`, Asesor → `/Advisor`) | Student |
| Perfil | `/Profile`, `/Profile/Edit` | Student |
| Calculadora y presupuestos | `/Budget` (GET/POST), `/Budget/Save` (POST), `/Budget/List`, `/Budget/Details/{id}`, `/Budget/ExportCsv/{id}` | Student (solo los propios) |
| Plan de viaje y documentos | `/Checklist`, `/Checklist/Upload` (POST), `/Checklist/ViewFile/{id}` | Student (solo los propios) |
| (ruta antigua) Mis documentos | `/Documents` → redirige a `/Checklist` | Student |
| Chat con mi asesor | `/Chat`, `/Chat/Send` (POST), `/Chat/Poll` (JSON) | Student |
| Solicitud de contacto | `/AdvisorRequests/Create` | Student |
| Panel del asesor | `/Advisor` | Advisor |
| Chat con estudiantes | `/Chat/Inbox`, `/Chat/Conversation/{id}`, `/Chat/Reply` (POST), `/Chat/Poll` (JSON) | Advisor |
| Revisar documentos | `/Reviews`, `/Reviews/ViewFile`, `/Reviews/Approve` y `/Reviews/Reject` (POST) | Advisor |
| Solicitudes de contacto | `/AdvisorRequests`, `/AdvisorRequests/MarkAttended/{id}` (POST) | Advisor |
| Panel general | `/Admin` | Admin |
| Auditoría | `/Admin/Audit`, `/Admin/AuditCsv` | Admin |
| Usuarios y asesores | `/Admin/Users`, `/Admin/CreateAdvisor`, `/Admin/ToggleUserActive/{id}` (POST) | Admin |
| Configuración | `/Admin/Settings` | Admin |
| Catálogo (CRUD) | `/Courses/...`, `/AgencyServices/...`, `/CostItems/...`, `/Requirements/...`, `/OfficialSources/...` | Admin (🔐 huella) |
| Seguridad (mis huellas) | `/Security`, `/Security/RegisterOptions` y `/Security/RegisterComplete` (POST JSON), `/Security/Delete/{id}` (POST) | Con sesión |
| Verificar identidad (30 min) | `/Security/Verify`, `/Security/VerifyOptions` y `/Security/VerifyComplete` (POST JSON), `/Security/VerifyPassword` (POST) | Admin / Advisor |
| Entrar con huella | `/Access/BiometricOptions` y `/Access/BiometricLogin` (POST JSON) | Visitante |
| Turno del asesor | `/Advisor/ToggleDuty` (POST) | Advisor |

*🔐 = la acción exige haber puesto la huella en los últimos 30 minutos (`[RequireRecentVerification]`): todo el catálogo, Configuración, Usuarios, crear asesor, activar/desactivar usuarios, exportar auditoría (Admin) y Revisar documentos (Asesor).*

---

## Sección 5 – Sprints

### Sprint 0 — Definición del alcance y requisitos + arranque del proyecto
**Fechas (cronograma):** 19-nov → 20-nov · **Responsable:** Ambos

#### Objetivo
Entender el proyecto y la forma de trabajo de la clase, verificar el entorno, crear el proyecto base y dejar documentados el alcance y las decisiones técnicas.

#### Qué se hizo
- Lectura de `docs/contexto/` (guía MVC+EF, miniperfil, cronograma) y de `referencia/appMvcEf/`.
- Verificación del entorno (.NET 10, LocalDB; falta `dotnet-ef`).
- Creación del proyecto MVC `RutaEuropa`, solución `RutaEuropa.slnx`, `.gitignore` y repositorio git (sin commits).
- Instalación de los dos paquetes NuGet permitidos y cadena de conexión.
- Instalación de `dotnet-ef` 10.0.15 y de `System.Security.Cryptography.Pkcs` 9.0.21 (excepción aprobada) → build con 0 errores y 0 advertencias.
- Primer commit del repositorio.
- Creación de `CLAUDE.md` y de esta bitácora (secciones 1 y 2).

#### Archivos creados/modificados

| Archivo | Acción | Para qué sirve |
|---|---|---|
| `RutaEuropa.slnx` | Creado | Solución que agrupa el proyecto (se abre con Visual Studio) |
| `RutaEuropa/` (plantilla MVC) | Creado | Proyecto web: `Controllers/`, `Views/`, `Models/`, `wwwroot/`, `Program.cs` |
| `RutaEuropa/RutaEuropa.csproj` | Modificado | Referencias a EF Core SqlServer y Tools 10.0.12 y Pkcs 9.0.21 |
| `RutaEuropa/appsettings.json` | Modificado | Cadena de conexión `DefaultConnection` a LocalDB, BD `DBRutaEuropa` |
| `.gitignore` | Creado | Evita subir `bin/`, `obj/`, archivos de usuario, etc. |
| `.git/` | Creado | Repositorio local con el commit del Sprint 0 |
| `CLAUDE.md` | Creado | Reglas del proyecto para que persistan entre sesiones |
| `docs/BITACORA_DESARROLLO.md` | Creado | Este documento |

#### Comandos ejecutados
```powershell
dotnet --version                     # muestra la versión del SDK: 10.0.400
dotnet ef --version                  # comprueba la herramienta de migraciones: NO instalada
sqllocaldb info                      # lista instancias LocalDB: MSSQLLocalDB existe (v17)
dotnet new mvc -n RutaEuropa -f net10.0   # crea el proyecto MVC desde la plantilla
dotnet new sln -n RutaEuropa         # crea la solución (.slnx en .NET 10)
dotnet sln add RutaEuropa/RutaEuropa.csproj  # agrega el proyecto a la solución
dotnet new gitignore                 # .gitignore estándar de .NET
git init                             # inicia el repositorio local
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.12
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.12
dotnet build                         # compila: 0 errores
dotnet run --launch-profile http     # arranca en http://localhost:5073
dotnet tool install --global dotnet-ef --version 10.0.*   # instala la herramienta de migraciones (10.0.15)
dotnet add package System.Security.Cryptography.Pkcs --version 9.0.21  # corrige la vulnerabilidad transitiva
dotnet build --no-incremental        # recompila todo: 0 errores, 0 advertencias
dotnet ef --version                  # confirma la herramienta: 10.0.15
git add . ; git commit -m "Sprint 0: ..."   # primer commit
```

#### Decisiones y por qué
- **MVC y no Razor Pages:** igual que en clase (ver 2.1).
- **Versión 10.0.12 de EF Core:** la misma que usa el proyecto de referencia, para evitar diferencias.
- **Nombre de BD `DBRutaEuropa`:** sigue el estilo de la guía (`DBStore`).
- **La solución está junto a `docs/` y `referencia/`**, y el proyecto dentro de `RutaEuropa/`, para separar código de documentación.

#### Cómo comprobar que funciona
1. En la carpeta raíz: `dotnet build` → "0 Errores".
2. `dotnet run --project RutaEuropa --launch-profile http`.
3. Abrir `http://localhost:5073` → se ve la página "Welcome" de la plantilla (título "Home Page - RutaEuropa").
4. `Ctrl + C` en la terminal para detenerla.

#### Errores encontrados y cómo se resolvieron
- **`dotnet ef` no existe:** la herramienta de migraciones no está instalada. Se necesitará en el Sprint 1. Solución: `dotnet tool install --global dotnet-ef --version 10.0.*` (aprobado e instalado: 10.0.15).
- **Advertencia NU1902/NU1903 (vulnerabilidad en `System.Security.Cryptography.Pkcs` 9.0.11):** es una dependencia *transitiva* (la trae `Microsoft.Data.SqlClient`, que a su vez trae EF Core SqlServer). No impide compilar ni ejecutar. El proyecto de referencia la resolvió agregando explícitamente `System.Security.Cryptography.Pkcs` 9.0.21. El equipo aprobó la misma solución como excepción (ver 2.4.1). Resultado: 0 advertencias.

#### Pendientes / deuda técnica
- Ninguno. Se continúa con el Sprint 1 (base de datos y modelos).

---

### Sprint 1 — Base de datos y modelos + prototipos de interfaz
**Fechas (cronograma):** 21-nov → 23-nov · **Responsables:** Stif (BD y modelos) · Franz (prototipos)

#### Objetivo
Crear todas las entidades del sistema, generar la base de datos con una migración, cargar datos de ejemplo de forma idempotente y documentar el modelo de datos y los prototipos de pantallas.

#### Qué se hizo
- 5 enums en `Models/Enums/` y 14 entidades en `Models/` (14 tablas, incluida `AppSettings`) con Data Annotations y mensajes en español.
- `Data/AppDbContext.cs` con 14 `DbSet` y reglas Fluent API (decimal, índices únicos, clave compuesta, 1–1, comportamientos de borrado).
- Registro del contexto en `Program.cs`.
- Migración `InitialCreate` aplicada → BD `DBRutaEuropa` con 14 tablas + historial de migraciones.
- `Data/DbSeeder.cs` idempotente, ejecutado al arrancar.
- Bitácora: secciones 3 (modelo + diagrama ER) y 4 (wireframes + tabla de rutas).

#### Archivos creados/modificados

| Archivo | Acción | Para qué sirve |
|---|---|---|
| `Models/Enums/CostType.cs`, `RequirementStage.cs`, `RequirementCondition.cs`, `DocumentStatus.cs`, `AdvisorRequestStatus.cs` | Creados | Listas cerradas de valores (tipo de costo, etapa, condición, estados) |
| `Models/Rol.cs`, `User.cs` | Creados | Roles y usuarios (con `PasswordHash`, no contraseña) |
| `Models/StudentProfile.cs` | Creado | Perfil 1–1 con PK compartida (como Warranty en clase) |
| `Models/OfficialSource.cs`, `Course.cs`, `AgencyService.cs`, `CostItem.cs`, `Requirement.cs` | Creados | Catálogo administrable con fuente y fecha de verificación |
| `Models/UserRequirementProgress.cs`, `UserDocument.cs` | Creados | Progreso del checklist y documentos del usuario |
| `Models/BudgetEstimate.cs`, `BudgetEstimateLine.cs` | Creados | Presupuesto guardado (foto) con totales separados |
| `Models/AdvisorRequest.cs`, `AppSetting.cs` | Creados | Solicitudes al asesor y configuración clave/valor |
| `Data/AppDbContext.cs` | Creado | DbContext + reglas Fluent API |
| `Data/DbSeeder.cs` | Creado | Datos iniciales idempotentes |
| `Program.cs` | Modificado | `AddDbContext<AppDbContext>` + llamada al seeder al arrancar |
| `Migrations/20261124020411_InitialCreate.cs` (+ Designer y Snapshot) | Generados | Instrucciones para crear todas las tablas |
| `docs/BITACORA_DESARROLLO.md` | Modificado | Secciones 3, 4 y Sprint 1 |

#### Comandos ejecutados
```powershell
dotnet build                                  # tras cada paso: 0 errores, 0 advertencias
dotnet ef migrations add InitialCreate        # genera la migración a partir de los modelos
dotnet ef database update                     # crea la BD DBRutaEuropa y aplica la migración
sqlcmd -S "(localdb)\MSSQLLocalDB" -d DBRutaEuropa -Q "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES"  # lista las tablas
dotnet run --launch-profile http              # (2 veces) arranca la app y ejecuta el seeder
sqlcmd ... "SELECT COUNT(*) FROM ..."         # cuenta filas de cada tabla para comprobar que no se duplican
```
*Equivalencia con la guía:* `dotnet ef migrations add X` = `Add-Migration X`; `dotnet ef database update` = `Update-Database` (Consola del Administrador de Paquetes de Visual Studio).

#### Decisiones y por qué
- **Fluent API además de Data Annotations:** las anotaciones validan formularios (mensajes en español); la Fluent API define reglas de BD que las anotaciones no cubren bien (clave compuesta, índice único, tipo de borrado, precisión decimal).
- **Clave compuesta en `UserRequirementProgress`:** un usuario solo puede tener un registro por requisito; la propia BD lo garantiza.
- **PK compartida en `StudentProfile`:** el perfil no necesita id propio; su id *es* el del usuario (patrón Warranty de clase).
- **Restrict vs Cascade:** ver 3.4. En SQL Server, `Restrict` se ve como `NO_ACTION` (comprobado con `sys.foreign_keys`).
- **`BudgetEstimate.CourseId` con FK:** permite consultar el curso del presupuesto; como los cursos se desactivan y no se borran, nunca se rompe.
- **`AdvisorRequest.UserId` con SetNull:** las solicitudes son historial de la agencia.
- **Seeder sin `Migrate()` automático:** la BD se crea con `dotnet ef database update`, como en la guía. Si alguien ejecuta la app sin aplicar la migración, verá un error de "tabla no existe": la solución es correr ese comando.
- **Idempotencia:** antes de cada grupo se pregunta `AnyAsync()` (¿ya hay datos?) o se busca por email/nombre; si existe, no se inserta.
- **Tipo de cambio `EurToBobRate` no se siembra:** es un valor real cambiante; lo cargará el Admin en el Sprint 4.
- **Datos de ejemplo:** todos con `Description` que empieza por "EJEMPLO – SIN VERIFICAR:", `LastVerifiedDate = NULL` y sin fuente asignada. Los nombres de escuelas son ficticios ("Escuela Ejemplo Dublín/Cork"). Las 2 fuentes son dominios oficiales (irishimmigration.ie, gov.ie) sin afirmar ninguna cifra.

**Datos sembrados:** 2 roles · 2 usuarios (1 con perfil) · 2 fuentes · 3 cursos · 3 servicios · 8 costos (6 pagos, 2 fondos; 2 por semana) · 10 requisitos (6 antes del viaje, 4 después de llegar; 3 con condición distinta de *Always*: menores, rechazo previo, planea trabajar).

#### Cómo comprobar que funciona
1. `dotnet ef database update --project RutaEuropa` → "Done." (o "No migrations were applied" si ya estaba).
2. Ver las tablas: en Visual Studio → **Ver → Explorador de objetos de SQL Server** → `(localdb)\MSSQLLocalDB` → Bases de datos → `DBRutaEuropa` → Tablas (14 + `__EFMigrationsHistory`). O con:
   `sqlcmd -S "(localdb)\MSSQLLocalDB" -d DBRutaEuropa -Q "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES"`
3. `dotnet run --project RutaEuropa --launch-profile http`, abrir `http://localhost:5073` (sigue la página de plantilla), `Ctrl+C`.
4. Contar: `SELECT COUNT(*) FROM CostItems` → 8. Ejecutar la app otra vez y volver a contar → sigue en 8.
5. Ver hash: `SELECT Email, PasswordHash FROM Users` → empieza por `AQAAAAIAAYag...` (84 caracteres), no la contraseña.

**Resultado real obtenido:** ejecución 1 y 2 → Rols 2 · Users 2 · Profiles 1 · Sources 2 · Courses 3 · Services 3 · CostItems 8 · Requirements 10 (sin duplicados). HTTP 200 en ambas.

#### Errores encontrados y cómo se resolvieron
- **Error de comillas en la terminal** al crear varios archivos a la vez con un script de Bash: se crearon uno por uno con el editor. No afectó al código.
- **Caracteres "raros" (Matr�cula) en la salida de `sqlcmd`:** es solo la codificación de la consola de Windows. Se comprobó que la BD guarda bien el Unicode (`UNICODE()` de la raya "–" devuelve 8211). Las columnas de texto son `nvarchar`.
- **Aviso "Failed to determine the https port"** al correr con el perfil `http`: es informativo (no hay puerto HTTPS en ese perfil). Con el perfil `https` desaparece.

#### Pendientes / deuda técnica
- ~~La UI todavía es la plantilla~~ → resuelto en el Sprint 2.
- Las insignias "⚠ Sin verificar / ✔ Verificado" se implementarán al mostrar catálogos (Sprints 3–5).

---

### Sprint 2 — Configuración y autenticación + Layout, navegación y dashboard
**Fechas (cronograma):** 24-nov → 26-nov · **Responsables:** Stif (configuración y autenticación) · Franz (layout, navegación y dashboard)

#### Objetivo
Que un visitante pueda registrarse, iniciar y cerrar sesión de forma segura. Que cada rol vea su propio menú y que un Student no pueda entrar a páginas de Admin. Además, una portada pública y un dashboard inicial.

#### Qué se hizo
- Autenticación por cookies en `Program.cs`, con rutas de login y de acceso denegado, expiración de 60 minutos renovable y cookie `HttpOnly`.
- `AccessController`: Registro (crea un Student y su perfil vacío), Login (verifica el hash y crea los claims), Logout (POST) y Denied.
- ViewModels de login y registro. La contraseña pide mínimo 8 caracteres, con al menos una letra y un número.
- `_Layout.cshtml` con la marca, un menú distinto según el rol y el aviso legal en el pie. Colores propios en `site.css`.
- Portada pública y página de aviso legal (`/Home/Privacy`).
- `DashboardController` con `[Authorize]`: saludo, % de perfil y de checklist (por ahora 0) y último presupuesto. El presupuesto ya se consulta de verdad, así que muestra el estado vacío.
- `AdminController` mínimo con `[Authorize(Roles="Admin")]` para probar el acceso denegado. El panel completo llega en el Sprint 4.
- Después de entrar, el Admin va a `/Admin` y el Student a `/Dashboard`.

#### Autenticación vs. autorización y qué es un claim
- **Autenticación = ¿quién eres?** El sistema comprueba tu identidad (correo + contraseña) y te entrega una cookie. Es como mostrar el carnet en la puerta.
- **Autorización = ¿qué puedes hacer?** Con tu identidad ya conocida, el sistema decide si puedes entrar a una página. Es como la pulsera VIP: estás dentro del evento, pero no todos pasan a la zona VIP. `[Authorize]` pide sesión; `[Authorize(Roles="Admin")]` además pide el rol Admin.
- **Claim** = un dato sobre el usuario guardado dentro de la cookie cifrada. Usamos 4: `NameIdentifier` (el UserId real), `Name` (nombre completo), `Email` y `Role`. Los controladores leen el UserId del claim y **nunca** de la URL.
- Por eso, en `Program.cs`, `UseAuthentication()` va **antes** que `UseAuthorization()`: primero se averigua quién eres y después qué puedes hacer.

#### Archivos creados/modificados

| Archivo | Acción | Para qué sirve |
|---|---|---|
| `Program.cs` | Modificado | `AddAuthentication().AddCookie(...)` y `UseAuthentication()` antes de `UseAuthorization()` |
| `Models/ViewModels/LoginViewModel.cs` | Creado | Campos del formulario de login (+ ReturnUrl) |
| `Models/ViewModels/RegisterViewModel.cs` | Creado | Campos del registro con validaciones y confirmación de contraseña. **No tiene RolId** |
| `Models/ViewModels/DashboardViewModel.cs` | Creado | Datos que muestra el dashboard |
| `Controllers/AccessController.cs` | Creado | Login, Register, Logout (POST), Denied |
| `Controllers/DashboardController.cs` | Creado | Dashboard con `[Authorize]` |
| `Controllers/AdminController.cs` | Creado | Panel Admin mínimo con `[Authorize(Roles="Admin")]` |
| `Views/Access/Login.cshtml`, `Register.cshtml`, `Denied.cshtml` | Creados | Pantallas de acceso |
| `Views/Dashboard/Index.cshtml` | Creado | Tarjetas de perfil, checklist, último presupuesto y accesos rápidos |
| `Views/Admin/Index.cshtml` | Creado | Página provisional del panel |
| `Views/Shared/_Layout.cshtml` | Modificado | Marca, menú por rol, botón Salir (POST) y aviso legal |
| `Views/Shared/_Layout.cshtml.css` | Modificado | Se quitó el pie de altura fija de la plantilla, que cortaba el aviso legal |
| `Views/Home/Index.cshtml`, `Privacy.cshtml` | Modificados | Portada pública y aviso legal completo |
| `wwwroot/css/site.css` | Modificado | Color de marca, pie de página siempre abajo y estilos de portada |

#### Comandos ejecutados
```powershell
dotnet build                              # tras cada paso: 0 errores, 0 advertencias
dotnet run --launch-profile http          # arranca la app en http://localhost:5073
bash test_s2.sh                           # 14 pruebas HTTP con curl (cookies + token antiforgery)
sqlcmd -S "(localdb)\MSSQLLocalDB" -d DBRutaEuropa -Q "SELECT Email, PasswordHash FROM Users"  # comprobar el hash
```

#### Decisiones y por qué
- **El rol lo pone el servidor, no el formulario.** El ViewModel de registro no tiene `RolId`. Aunque alguien agregue `RolId=1` a la petición, se ignora: así se evita el *sobre-posting*.
- **Mismo mensaje para todo fallo de login** ("Credenciales inválidas."): un atacante no puede saber qué correos están registrados. Un usuario desactivado (`IsActive = false`) tampoco puede entrar.
- **Email normalizado** (sin espacios y en minúsculas) al registrar y al entrar: `Ana@Mail.com` y `ana@mail.com` son la misma cuenta.
- **Logout por POST con token**: si fuera un enlace, otra página podría cerrar tu sesión con solo cargar ese enlace.
- **ReturnUrl solo local** (`Url.IsLocalUrl`): evita que un enlace malicioso use nuestro login para redirigir a un sitio falso.
- **Expiración de 60 minutos con renovación** (`SlidingExpiration`): la sesión no se corta mientras el usuario está activo.
- **Admin mínimo ya en este sprint**: hacía falta una URL de Admin real para cumplir la DoD ("un Student ve Acceso denegado").
- **El último presupuesto ya se consulta de verdad** porque es una sola consulta. Los porcentajes quedan en 0 hasta los Sprints 3 y 5.

#### Cómo comprobar que funciona
1. `dotnet run --project RutaEuropa --launch-profile http` → abrir `http://localhost:5073`. Se ve la portada y el menú **Inicio · Entrar · Registrarse**.
2. **Registrarse** con un correo nuevo y la contraseña `Clave1234`. Vuelve al login con "¡Cuenta creada!".
3. Probar el mismo correo otra vez → "Ya existe una cuenta con este correo.". Probar la contraseña `abc` → mensaje de contraseña débil.
4. **Entrar** con la cuenta nueva → Dashboard "Hola, …". El menú muestra Dashboard · Perfil · Presupuesto · Checklist · Documentos · Contactar asesor.
5. Escribir a mano `http://localhost:5073/Admin` → página **Acceso denegado**.
6. **Salir** → vuelve a la portada. Abrir `/Dashboard` → pide iniciar sesión.
7. Entrar como `admin@rutaeuropa.test` / `Admin123!` → va directo al **Panel administrativo**. El menú solo muestra "Panel Admin".
8. En la BD: `SELECT Email, PasswordHash FROM Users` → todos los hash empiezan por `AQAAAAIAAYag…`. Ninguno contiene la contraseña.

**Resultado real obtenido (14 pruebas HTTP automáticas):**

| # | Prueba | Resultado |
|---|---|---|
| 1 | Menú de visitante | Entrar, Registrarse ✔ |
| 2 | Visitante → /Dashboard | 302 a `/Access/Login?ReturnUrl=%2FDashboard` ✔ |
| 3 | Registro válido | 302 a Login ✔ |
| 4 | Email repetido | "Ya existe una cuenta con este correo." ✔ |
| 5 | Contraseña débil | Mensaje de validación ✔ |
| 6 | POST sin token antiforgery | **400 Bad Request** ✔ |
| 7 | Login incorrecto / correo inexistente | "Credenciales inválidas." (igual en ambos) ✔ |
| 8 | Login correcto Student | 302 a `/Dashboard` ✔ |
| 9 | Dashboard y menú Student | "Hola, Ana Prueba" + 6 opciones ✔ |
| 10 | Student → /Admin | 302 a `/Access/Denied` → "Acceso denegado" ✔ |
| 11 | Logout y volver a /Dashboard | 302 a Login ✔ |
| 12 | Login Admin | 302 a `/Admin`, menú "Panel Admin" ✔ |
| 13 | Login Student demo | 302 a `/Dashboard` ✔ |
| 14 | ReturnUrl externo (`https://evil.example.com`) | Ignorado, va a `/Dashboard` ✔ |

En la BD, los 3 usuarios (admin, estudiante demo y el de prueba) tienen la contraseña **hasheada**, y los Students tienen su perfil creado. También se revisó en el navegador: escritorio y celular (375 px), donde el menú se convierte en botón ☰.

#### Errores encontrados y cómo se resolvieron
- **El aviso legal del pie se cortaba**: la plantilla define el pie con `position:absolute`, `white-space:nowrap` y `line-height:60px`. Se reemplazó por un layout flexible (`body` en columna) que mantiene el pie abajo y permite varias líneas.
- **La prueba automática no encontraba "Credenciales inválidas."**: Razor escribe las tildes como entidades HTML (`inv&#xE1;lidas`). No es un error: el navegador las muestra bien. Se ajustó la búsqueda de la prueba.
- **"Error occurred during LocalDB instance startup: SQL Server process failed to start"** al usar la flecha verde de Visual Studio. *Causa:* la instancia `MSSQLLocalDB` estaba en estado "Detenido" y no logró arrancar sola. Además, la app lanzada por VS quedó colgada (proceso `RutaEuropa.exe` hijo de `VsDebugConsole.exe`), sin responder y bloqueando el `.exe`, lo que hacía fallar `dotnet build` con MSB3027. *Solución:* `sqllocaldb stop MSSQLLocalDB` → `sqllocaldb start MSSQLLocalDB` (arrancó a la primera, sin `-k`) y detener el proceso colgado. Después: build 0/0, la app responde con el perfil `http`, el login de Student y de Admin funciona y `SELECT COUNT(*) FROM Users` devuelve 3. - **La flecha verde seguía sin abrir la app aunque LocalDB ya estaba "En ejecución".** *Diagnóstico:* la misma app funcionaba fuera de Visual Studio (con `dotnet run`, con el perfil `https` y lanzando el `.exe` directamente). El Visor de eventos de Windows mostró que, al lanzarla desde VS, el cliente de LocalDB intentaba iniciar SQL Server y Windows lo rechazaba con el error 575 ("La aplicación no se pudo iniciar correctamente"). En el `error.log` de la instancia no había ningún intento de conexión a esa hora. También se descartaron otras causas: VS tenía abierta la solución correcta, no estaba como Administrador y el certificado HTTPS de desarrollo es de confianza. Se detectó que VS usa el perfil **`https`** (`ActiveDebugProfile` en `RutaEuropa.csproj.user`), no `http`. *Solución y explicación final:* al cerrar y reabrir Visual Studio, la app de VS encendió LocalDB por su cuenta (23:46) y desde entonces funciona: login correcto y `COUNT(*) FROM Users` = 3. **Hallazgo clave:** LocalDB arranca `sqlservr.exe` como *proceso hijo* del primer programa que se conecta, y una instancia encendida desde un entorno no siempre es visible desde otro. La consola de pruebas del asistente corre aislada (dentro de un *Job Object* de Windows). Durante el Sprint 2, el asistente encendió LocalDB desde esa consola; lo más probable es que por eso la app de VS no pudiera ni usar esa instancia ni encender otra (error 575). Ahora pasa lo inverso: la instancia encendida por VS funciona para la app, pero desde la consola aislada `sqllocaldb info` dice "Detenido" y `start` falla. Se verificó la BD conectando directo a su *named pipe* (`np:\\.\pipe\LOCALDB#…\tsql\query`, con `-No`). **Regla nueva:** si la app está corriendo desde Visual Studio, el asistente no ejecuta `sqllocaldb stop/start`. Comprueba la BD a través de la app (login) o del pipe, y compila en una carpeta aparte (`-o`) para no chocar con el `.exe` en uso.
- **Guía rápida si la app no abre desde Visual Studio:**
  1. `sqllocaldb info MSSQLLocalDB` → si dice "Detenido": `sqllocaldb stop MSSQLLocalDB` y luego `sqllocaldb start MSSQLLocalDB`.
  2. Probar **Depurar → Iniciar sin depurar (Ctrl+F5)**.
  3. Cerrar Visual Studio por completo, reabrir `RutaEuropa.slnx` y volver a ejecutar.
  4. Si un `RutaEuropa.exe` quedó colgado (el build falla con MSB3027 "archivo bloqueado"), detenerlo desde el Administrador de tareas.
  5. Si nada funciona: `dotnet run --project RutaEuropa --launch-profile http` desde una terminal y abrir `http://localhost:5073`.

#### Pendientes / deuda técnica
- ~~Los enlaces del menú a Perfil, Presupuesto, Checklist, Documentos y Contactar asesor dan **404**~~ → Perfil y Presupuesto resueltos en el Sprint 3; Checklist, Documentos y Contactar asesor siguen pendientes (Sprints 5 y 6).
- ~~Los % del dashboard son 0~~ → el % de perfil es real desde el Sprint 3; el de checklist llega en el Sprint 5.
- En la BD local quedó el usuario de prueba `prueba2119@rutaeuropa.test`, creado por las pruebas. Es inofensivo y desaparece al recrear la BD en el Sprint 8.

---

### Sprint 3 — Perfil y personalización + Calculadora de presupuesto
**Fechas (cronograma):** 26-nov → 28-nov · **Responsables:** Stif y Franz

#### Objetivo
Que el estudiante pueda completar y editar su perfil, ver en el dashboard cuánto tiene completo, y calcular un presupuesto que muestre **por separado** lo que pagará y lo que debe demostrar. Además, que pueda guardarlo, listarlo, verlo y exportarlo a CSV, sin poder ver los presupuestos de otros usuarios.

#### Arranque en una PC nueva (antes del sprint)
La flecha verde no hacía nada porque en esta PC **no existía la base de datos**: la BD vive en LocalDB y no viaja con la carpeta del proyecto. Se resolvió así:
1. `dotnet tool install --global dotnet-ef --version 10.0.*` → instaló `dotnet-ef` 10.0.15.
2. `sqllocaldb start MSSQLLocalDB` (estaba "Detenido").
3. `dotnet ef database update` → creó `DBRutaEuropa` aplicando `InitialCreate`.
4. `dotnet run --launch-profile http` → el seeder cargó los datos y el login del estudiante demo funcionó.

Los pasos 2 a 4 se ejecutaron en la **terminal del usuario** (no en la consola aislada del asistente). Así LocalDB queda encendido en un entorno que Visual Studio sí puede usar (ver la regla ⚠ del Sprint 2).

#### Qué se hizo
**Parte A – Perfil**
- `ProfileViewModel` con validaciones en español: teléfono con formato, semanas de 1 a 52, fecha de nacimiento razonable (no futura, entre 10 y 100 años) y fecha deseada de inicio dentro de 5 años como máximo. Incluye el combo de cursos y **no tiene UserId**.
- `ProfileController` (`[Authorize]`): `Index` (ver), `Edit` GET/POST. Siempre usa el `UserId` del claim. Si el usuario no tiene perfil (p. ej. el Admin), lo crea al guardar.
- `Services/ProfileCompletion.cs`: calcula el % de perfil completo con 7 datos (teléfono, fecha de nacimiento, ciudad, ocupación, fecha de inicio, semanas y curso preferido). El dashboard ya muestra el % real.

**Parte B – Calculadora**
- `Services/BudgetCalculator.cs`: clase estática sin acceso a BD. Recibe curso, semanas, servicios y costos, y devuelve un `BudgetResult` con **dos listas y dos totales separados**: `PaymentLines`/`TotalPaymentsEur` y `FundLines`/`TotalFundsEur`. A propósito no existe un "total general".
  - Curso: `WeeklyPriceEur × semanas` → Pago.
  - Servicios de la agencia elegidos: precio fijo → Pago.
  - CostItems: obligatorios siempre y opcionales solo si se marcaron; `× semanas` si `IsPerWeek`. Van a Pagos o a Fondos según su `CostType`.
- `BudgetController` (`[Authorize]`):
  - `Index` GET: formulario precargado con el curso preferido y las semanas del perfil.
  - `Index` POST: calcula y muestra el resultado. Todavía no guarda nada.
  - `Save` POST: **vuelve a calcular en el servidor** y guarda `BudgetEstimate` + `BudgetEstimateLine` como foto.
  - `List`: "Mis presupuestos" con un reporte LINQ `group by ... into ... select new BudgetSummaryViewModel`.
  - `Details/{id}` y `ExportCsv/{id}`: solo si el presupuesto es del usuario; si no, 404.
- Vistas: calculadora con dos bloques ("💳 Lo que pagarás" y "🏦 Lo que debes tener disponible / demostrar"), aviso legal destacado, tabla por ítem con la insignia de verificación (partial `_VerificationBadge`), "Mis presupuestos" y detalle.
- Equivalente en Bs.: se muestra **solo si** existe el `AppSetting` `EurToBobRate`. Como el seeder no lo carga, por ahora no aparece. El Admin podrá cargarlo en el Sprint 4.
- Dashboard: botón "Mis presupuestos" en la tarjeta del último presupuesto.

#### Archivos creados/modificados

| Archivo | Acción | Para qué sirve |
|---|---|---|
| `Models/ViewModels/ProfileViewModel.cs` | Creado | Formulario del perfil + validaciones (`IValidatableObject` para fechas) |
| `Services/ProfileCompletion.cs` | Creado | % de perfil completo |
| `Controllers/ProfileController.cs` | Creado | Ver y editar el perfil propio |
| `Views/Profile/Index.cshtml`, `Edit.cshtml` | Creados | Pantallas del perfil |
| `Services/BudgetCalculator.cs` | Creado | Lógica del cálculo (`BudgetLine`, `BudgetResult`, `BudgetCalculator`) |
| `Models/ViewModels/BudgetViewModel.cs` | Creado | Formulario de la calculadora + resultado |
| `Models/ViewModels/BudgetSummaryViewModel.cs` | Creado | Fila del reporte "Mis presupuestos" |
| `Controllers/BudgetController.cs` | Creado | Calcular, guardar, listar, detalle y CSV |
| `Views/Budget/Index.cshtml`, `List.cshtml`, `Details.cshtml` | Creados | Pantallas de la calculadora |
| `Views/Shared/_VerificationBadge.cshtml` | Creado | Insignia "⚠ Sin verificar" / "✔ Verificado el … · Fuente" reutilizable |
| `Controllers/DashboardController.cs`, `Models/ViewModels/DashboardViewModel.cs` | Modificados | % de perfil real |
| `Views/Dashboard/Index.cshtml` | Modificado | Botón "Mis presupuestos" |

No hubo migración: las tablas `StudentProfiles`, `BudgetEstimates` y `BudgetEstimateLines` ya existían desde el Sprint 1.

#### Comandos ejecutados
```powershell
dotnet tool install --global dotnet-ef --version 10.0.*   # PC nueva: herramienta de migraciones
sqllocaldb start MSSQLLocalDB                             # enciende LocalDB
dotnet ef database update                                 # crea la BD en esta PC
dotnet build --no-incremental                             # tras cada paso: 0 errores, 0 advertencias
dotnet run --launch-profile http                          # pruebas en http://localhost:5073
sqlcmd -S "(localdb)\MSSQLLocalDB" -d DBRutaEuropa -Q "SELECT COUNT(*) FROM Users; SELECT COUNT(*) FROM BudgetEstimates; SELECT COUNT(*) FROM BudgetEstimateLines"
```

#### Decisiones y por qué
- **Pagos y fondos nunca se suman:** `BudgetResult` no tiene una propiedad de total general, así que es imposible mostrarlo por error. En pantalla, en el detalle y en el CSV son dos bloques con textos distintos.
- **El formulario solo manda ids y semanas:** los precios siempre se leen de la BD. Al guardar se **recalcula** en el servidor; nunca se confía en montos que vengan del navegador.
- **Solo catálogos activos** (`IsActive = true`) entran en el cálculo. Así, lo que el Admin desactive deja de aparecer, pero los presupuestos viejos no cambian.
- **Foto del presupuesto:** cada línea copia el concepto (con el detalle "20 sem × € 250,00") y el monto. Las insignias de verificación se muestran al calcular. En el presupuesto guardado no se muestran, porque la foto no guarda la fecha de verificación.
- **Privacidad:** `Details` y `ExportCsv` buscan por `BudgetEstimateId` **y** `UserId` del claim. Si el presupuesto es de otro, responden 404 (como si no existiera), sin revelar que existe.
- **`BudgetCalculator` estático y sin BD:** solo hace cuentas. El controlador carga los datos y se los pasa. Es lo más simple de explicar y de probar.
- **CSV para Excel en español:** separador `;`, coma decimal (`es-BO`) y BOM UTF-8 para que se vean bien las tildes y el símbolo €.
- **% de perfil con 7 datos:** las casillas sí/no y las notas no cuentan, porque "No" también es una respuesta completa.
- **Validaciones de fechas en el ViewModel (`IValidatableObject`)**, porque dependen de la fecha de hoy y un atributo fijo no sirve. Nota: ASP.NET ejecuta `Validate()` solo si las validaciones de atributos pasaron. Por eso, si hay 60 semanas y una fecha futura a la vez, primero aparece el error de semanas.

#### Cómo comprobar que funciona
1. Entrar como `estudiante@rutaeuropa.test` / `Estudiante123!` → el dashboard muestra el % de perfil.
2. **Perfil → Editar**: con 60 semanas aparece "Las semanas de curso deben estar entre 1 y 52."; con fecha de nacimiento futura, "La fecha de nacimiento no puede ser futura.". Con datos válidos → "Tu perfil se guardó correctamente.".
3. **Presupuesto**: el curso y las semanas vienen del perfil. Marcar servicios y costos → **Calcular** → dos bloques.
4. **Guardar presupuesto** → detalle → **Descargar CSV** → **Mis presupuestos**.
5. Entrar con otro usuario y abrir `/Budget/Details/1` → 404.

**Resultado real obtenido** (Inglés Intensivo, 20 semanas, + Asesoría, + Transporte local, + Fondos para imprevistos):

| # | Prueba | Resultado |
|---|---|---|
| 1 | Perfil con 60 semanas | "Las semanas de curso deben estar entre 1 y 52." (servidor) ✔ |
| 2 | Perfil con fecha de nacimiento 01/01/2030 | "La fecha de nacimiento no puede ser futura." ✔ |
| 3 | Perfil válido | Guardado; 100% en el perfil y en el dashboard ✔ |
| 4 | Calculadora precargada | Curso = Inglés Intensivo, Semanas = 20 (del perfil) ✔ |
| 5 | Pagos | 4.800 + 150 + 80 + 150 + 1.200 + 300 + 5.000 + 600 = **€ 12.280,00** (coincide con el cálculo a mano) ✔ |
| 6 | Fondos | 4.000 + 500 = **€ 4.500,00**, en un bloque aparte ✔ |
| 7 | Guardar | Redirige a `/Budget/Details/1`; en la BD: 1 presupuesto y 10 líneas ✔ |
| 8 | Mis presupuestos (LINQ group by) | 12.280,00 / 4.500,00 / 10 conceptos ✔ |
| 9 | CSV | 200, `text/csv`, `presupuesto_1.csv`, dos bloques separados ✔ |
| 10 | Admin abre `/Budget/Details/1` y `/Budget/ExportCsv/1` | **404** ✔ |
| 11 | POST a `/Budget/Save` sin token antiforgery | **400** ✔ |
| 12 | Visitante abre `/Budget` | Redirige al login ✔ |

Verificación de cierre: `sqllocaldb info` → "En ejecución"; build 0/0; perfil `http` responde en 5073; `COUNT(*) FROM Users` = 2.

#### Errores encontrados y cómo se resolvieron
- **La flecha verde no hacía nada en la PC nueva:** faltaban `dotnet-ef` y la BD. Ver "Arranque en una PC nueva" arriba.
- **Mensaje en inglés "Please enter a value less than or equal to 52":** lo generaba el atributo HTML `max="52"` del input, que jQuery Validate traduce con su mensaje por defecto. Se quitaron `min`/`max` del HTML: el `[Range]` del ViewModel ya genera la validación con el mensaje en español.
- **Encabezados azules:** `bg-primary` de Bootstrap es azul; solo los botones estaban en verde. Se usó la clase propia `bg-re-primary`.

#### Pendientes / deuda técnica
- PDF del presupuesto (QuestPDF): solo si el equipo lo pide.
- ~~El equivalente en Bs. aparecerá cuando el Admin cargue `EurToBobRate`~~ → pantalla de tipo de cambio hecha en el Sprint 4.
- No se puede borrar un presupuesto guardado (no lo pide el alcance). Se puede agregar si hace falta.
- Rediseño visual según la imagen de referencia (barra lateral, banner, tarjetas): pendiente de decidir en qué sprint.

---

### Sprint 4 — Panel administrativo y CRUD
**Fechas (cronograma):** 28-nov → 30-nov · **Responsable:** Stif

#### Objetivo
Que el Admin mantenga el catálogo (fuentes oficiales, cursos, servicios, costos y requisitos) desde la web, con fuente y fecha de verificación. Lo que esté en uso no se borra: se desactiva o se bloquea. Además, que el Admin edite el tipo de cambio y vea y desactive usuarios. Un Student no puede entrar a nada de esto.

#### Antes del sprint: CSV más legible (pedido del equipo)
El CSV del Sprint 3 se veía como una lista vertical donde "Curso" parecía un dato más y no una sección. Se rehízo en **formato horizontal**:
- `■ DATOS DEL PRESUPUESTO`: una fila de títulos (Curso, Semanas, Total a pagar, Fondos a demostrar, Fecha) y debajo una fila de valores.
- `■ LO QUE PAGARÁS (Pagos)` en las columnas A–B y `■ LO QUE DEBES TENER DISPONIBLE / DEMOSTRAR (Fondos)` en las columnas D–E, **lado a lado**, con una columna vacía de separación. Cada bloque tiene su TOTAL en la misma fila.
- `■ NOTAS` al final.
- La fecha va como texto ("24 de noviembre de 2026, 09:16") y en la última columna: así Excel no la convierte en número y no muestra `########`.
- **Límite de un CSV:** no puede guardar negritas, colores ni anchos de columna. Por eso las secciones se marcan con `■` y MAYÚSCULAS. Para tener formato real haría falta un `.xlsx` (paquete NuGet, p. ej. ClosedXML), que necesita aprobación.

#### Qué se hizo
- **Cultura de la app** (`Program.cs`): español de Bolivia con **punto decimal**, y mensajes del *model binding* en español. Ver "Errores".
- **Panel Admin** (`/Admin`): contadores (activos/total) de cursos, servicios, costos y requisitos; número de fuentes, estudiantes y solicitudes nuevas al asesor; y un aviso con cuántos datos activos siguen "⚠ Sin verificar".
- **Menú Admin**: Panel Admin · Catálogo ▾ (Cursos, Servicios, Costos, Requisitos, Fuentes oficiales) · Tipo de cambio · Usuarios.
- **CRUD completo** con `[Authorize(Roles="Admin")]` en cada clase:
  - `CoursesController` (construido primero y comentado paso a paso; es el modelo de los demás).
  - `OfficialSourcesController`, `AgencyServicesController`, `CostItemsController` y `RequirementsController` siguen el mismo patrón.
- **Verificación**: en cursos, costos y requisitos hay un combo de fuente oficial, un campo de fecha de verificación y el botón **"Marcar como verificado hoy"** (`site.js`, sin frameworks). Los listados muestran la insignia, que ahora es reutilizable (`VerificationBadgeViewModel` + partial `_VerificationBadge`).
- **Filtro** Activos / Inactivos / Todos en los listados (partial `_StatusFilter`).
- **Tipo de cambio** (`/Admin/Settings`): el `AppSetting` `EurToBobRate` se guarda con punto decimal. La calculadora y el detalle muestran "≈ Bs." solo si existe.
- **Usuarios** (`/Admin/Users`): lista de solo lectura (nombre, correo, rol, fecha y estado) con un botón Desactivar/Reactivar (POST con token). No puedes desactivarte a ti mismo.
- **Mensajes `TempData`** centralizados en el layout (éxito en verde y aviso en amarillo, con botón para cerrar).

#### Reglas de borrado (por qué cada entidad se comporta distinto)

| Entidad | ¿Quién la usa en la BD? | Al pulsar "Eliminar" |
|---|---|---|
| Curso | Perfiles (curso preferido) y presupuestos | **En uso → se desactiva**; sin uso → se borra |
| Requisito | Progreso del checklist y documentos | **En uso → se desactiva**; sin uso → se borra |
| Fuente oficial | Cursos, costos y requisitos | **En uso → se bloquea** con un mensaje (no tiene `IsActive`); sin uso → se borra |
| Costo | Nadie (los presupuestos guardan una copia) | Se ofrece **Desactivar (recomendado)** o "Borrar definitivamente" |
| Servicio | Nadie (los presupuestos guardan una copia) | Igual que Costo |

Desactivar es más seguro que borrar: el dato deja de usarse en cálculos nuevos, pero se puede reactivar desde "Editar" y no se rompe ningún dato de los estudiantes. Además, las FK con `Restrict` del Sprint 1 impedirían el borrado igualmente: la BD es la última barrera.

#### Archivos creados/modificados

| Archivo | Acción | Para qué sirve |
|---|---|---|
| `Program.cs` | Modificado | Cultura es-BO con punto decimal + mensajes de *binding* en español |
| `Controllers/AdminController.cs` | Modificado | Panel con contadores, tipo de cambio, usuarios y activar/desactivar |
| `Controllers/CoursesController.cs` | Creado | CRUD de cursos (patrón base) |
| `Controllers/OfficialSourcesController.cs`, `AgencyServicesController.cs`, `CostItemsController.cs`, `RequirementsController.cs` | Creados | CRUD del resto del catálogo |
| `Models/ViewModels/AdminViewModels.cs` | Creado | `AdminDashboardViewModel`, `SettingsViewModel`, `UserListItemViewModel` |
| `Models/ViewModels/CatalogFormViewModels.cs` | Creado | Entidad + combo de fuentes (`Course`, `CostItem`, `Requirement`) |
| `Models/ViewModels/VerificationBadgeViewModel.cs` | Creado | Datos de la insignia de verificación |
| `Models/Enums/EnumExtensions.cs` | Creado | `DisplayName()`: texto en español de un enum |
| `Services/VerificationRules.cs` | Creado | Fecha de verificación no futura y fuente obligatoria si hay fecha |
| `Services/BudgetCalculator.cs` | Modificado | `BudgetLine.ToBadge()` |
| `Controllers/BudgetController.cs` | Modificado | CSV horizontal |
| `Views/Admin/Index.cshtml`, `Settings.cshtml`, `Users.cshtml` | Creados/Modificados | Panel, tipo de cambio y usuarios |
| `Views/Courses/*`, `Views/OfficialSources/*`, `Views/AgencyServices/*`, `Views/CostItems/*`, `Views/Requirements/*` | Creados | Index, Create, Edit, Delete y `_Form` (+ Details en Cursos y Requisitos) |
| `Views/Shared/_StatusFilter.cshtml`, `_DeactivateOrDelete.cshtml`, `_VerificationBadge.cshtml` | Creados/Modificados | Piezas reutilizables |
| `Views/Shared/_Layout.cshtml` | Modificado | Menú Admin + mensajes TempData |
| `Views/Access/Login.cshtml`, `Views/Profile/Index.cshtml`, `Views/Budget/Details.cshtml` | Modificados | Se quitó su mensaje propio (ahora lo muestra el layout) |
| `wwwroot/js/site.js` | Modificado | Botón "Marcar como verificado hoy" |

No hubo migración: todas las tablas existían desde el Sprint 1.

#### Comandos ejecutados
```powershell
# Visual Studio tenía la app corriendo (RutaEuropa.exe hijo de VsDebugConsole.exe) y bloqueaba bin\:
# se compiló en otra carpeta y se probó en otro puerto, sin tocar la app de VS ni LocalDB.
dotnet build RutaEuropa.csproj -o <scratchpad>\build                 # 0 errores, 0 advertencias
dotnet <scratchpad>\build\RutaEuropa.dll --urls http://localhost:5080 --contentRoot <proyecto>
sqllocaldb info MSSQLLocalDB                                          # En ejecución
sqlcmd -S "(localdb)\MSSQLLocalDB" -d DBRutaEuropa -Q "SELECT COUNT(*) FROM Users; ..."   # conteos finales
```

#### Decisiones y por qué
- **Formularios con ViewModel (entidad + combo)** en Course/CostItem/Requirement, como `ProductWarranty` en clase. En Fuentes y Servicios (sin combo) se usa la entidad con `[Bind("...")]`, como `CategoriesController` en clase.
- **Nunca `Update(entidadDelFormulario)`**: en Edit se busca el registro por el id **de la ruta** y se copian los campos con `CopyFields` (lista blanca). Un id falso en el formulario no sirve de nada.
- **Enums validados** (`Enum.IsDefined`): si alguien manipula el combo y manda `CostType=9`, se rechaza.
- **"Verificado" exige fuente:** una insignia "✔ Verificado" sin decir dónde no sirve. Y la fecha no puede ser futura.
- **Punto decimal en toda la app:** ver "Errores". Efecto visible: los montos se ven como `12,280.00` en lugar de `12.280,00`. El CSV sigue con coma decimal porque es para Excel en español.
- **Usuarios: desactivar, no borrar.** Un usuario desactivado no puede iniciar sesión (regla del Sprint 2), pero sus datos se conservan. Su cookie actual sigue valiendo hasta que expire (máx. 60 min); para cortarla al instante haría falta validar la cookie en cada petición, lo que se deja como mejora.
- **Details** solo en Cursos y Requisitos (tienen más información y su uso). En Costos, Servicios y Fuentes el listado ya muestra todo.

#### Cómo comprobar que funciona
1. Entrar como `admin@rutaeuropa.test` / `Admin123!` → panel con contadores y el aviso "Hay 21 datos activos sin verificar".
2. **Catálogo → Cursos → + Nuevo curso** con precio `99.90` → aparece en la lista. **Eliminar** → como nadie lo usa, se borra.
3. **Eliminar** "Inglés Intensivo" (lo usa el perfil del estudiante demo) → aviso amarillo "se DESACTIVÓ". Aparece en el filtro **Inactivos**. **Editar** → marcar "Activo" → vuelve.
4. **Editar** un curso → fecha de verificación sin fuente → error. Elegir fuente → **Marcar como verificado hoy** → en la lista aparece "✔ Verificado el … · Fuente".
5. **Costos → + Nuevo costo** opcional por semana → aparece como casilla en `/Budget`. **Eliminar → Desactivar** → desaparece de la calculadora.
6. **Fuentes oficiales → Eliminar** una fuente en uso → "no se puede eliminar".
7. **Tipo de cambio** = `7.55` → en el detalle del presupuesto aparece "≈ Bs.".
8. **Usuarios → Desactivar** al estudiante demo → no puede entrar ("Credenciales inválidas."). **Reactivar**.
9. Entrar como estudiante y abrir `/Courses`, `/CostItems`, `/Requirements`, `/OfficialSources`, `/AgencyServices`, `/Admin/Users` → **Acceso denegado**.

**Resultado real obtenido** (pruebas sobre la app en el puerto 5080):

| # | Prueba | Resultado |
|---|---|---|
| 1 | 23 pantallas del Admin (Index/Create/Edit/Delete/Details) | Todas 200 ✔ |
| 2 | Crear curso con precio `99.90` / borrar sin uso | Creado / "eliminado" ✔ |
| 3 | Eliminar curso en uso (Intensivo) | Desactivado, aparece en Inactivos ✔ |
| 4 | Curso inválido (vacío, precio `abc`, fecha 2030 sin fuente) | 7 mensajes en español ✔ |
| 5 | Editar precio a `175.50` + verificado hoy + fuente | Guardado; insignia "✔ Verificado el 24/11/2026 · Fuente: gov.ie" ✔ |
| 6 | Fuente con URL inválida / fuente en uso / fuente sin uso | Error de URL / bloqueada / eliminada ✔ |
| 7 | Costo opcional nuevo → calculadora | Aparece "€ 12.50 /semana"; al desactivarlo desaparece ✔ |
| 8 | `CostType=9` manipulado | Rechazado ✔ |
| 9 | Servicio 150 → 155.50 | La calculadora muestra € 155.50 (luego se restauró) ✔ |
| 10 | Requisito nuevo con condición "Solo si planea trabajar" / borrar | Se ve la condición / eliminado ✔ |
| 11 | Tipo de cambio 0 / 7.55 | Error de rango / guardado; detalle: 12,280 × 7.55 = **Bs. 92,714.00** ✔ |
| 12 | Desactivar estudiante → login | "Credenciales inválidas." ✔; reactivado ✔ |
| 13 | Admin intenta desactivarse | Sin botón, muestra "(tú)" ✔ |
| 14 | Student en 13 URLs de Admin/catálogo + POST directo a `/Courses/Delete/1` | Todas → `/Access/Denied` ✔ |
| 15 | CSV horizontal | Pagos (A–B) y Fondos (D–E) lado a lado ✔ |

Al terminar se **restauraron los datos de ejemplo**: Intensivo activo, Tarde a 170 € y "sin verificar", y se borró el tipo de cambio de prueba (no es una cifra real). Conteo final: Users 2 · Cursos activos 3 · Costos 8 · Requisitos 10 · Fuentes 2 · Verificados 0 · AppSettings 0.

#### Errores encontrados y cómo se resolvieron
- **Números con coma vs. punto:** Windows está en español (coma decimal). El servidor leía "200.50" como 20050, y la validación del navegador (jQuery Validate) solo acepta punto, así que "200,50" daba un error en inglés. *Solución:* en `Program.cs`, `UseRequestLocalization` con una copia de la cultura `es-BO` que usa **punto** decimal. Las fechas siguen en español. Además, los mensajes de *model binding* se tradujeron ("El valor 'abc' no es válido para Precio por semana (EUR).").
- **`dotnet build` falló con MSB3027** (archivo bloqueado): Visual Studio tenía la app corriendo. Siguiendo la regla ⚠, no se detuvo esa app ni se tocó LocalDB: se compiló con `-o` en otra carpeta y se probó en el puerto 5080.
- **Advertencia CS8974 en Razor:** `@Html.GetEnumSelectList<RequirementCondition>()` dentro del HTML: Razor confunde `<RequirementCondition>` con una etiqueta. Se reemplazó por el método `DisplayName()`, más simple.

#### Pendientes / deuda técnica
- Listado de solicitudes al asesor (Sprint 6). En el panel solo se muestra el contador.
- Desactivar a un usuario no cierra su sesión ya abierta (como máximo dura 60 min).
- CSV con formato real (negritas/anchos) → requeriría `.xlsx` y un paquete NuGet aprobado.
- ~~Rediseño visual según la imagen de referencia~~ → hecho en el Sprint 5.

---

### Sprint 5 — Checklist y documentos + Lógica de requisitos + Rediseño visual
**Fechas (cronograma):** 29-nov → 2-dic · **Responsables:** Stif (lógica de requisitos) · Franz (checklist, documentos y diseño)

#### Objetivo
Que cada estudiante vea **solo los requisitos que le corresponden según su perfil**, en dos pestañas (Antes del viaje / Después de llegar), y pueda marcarlos como completados. El progreso se guarda y llega al dashboard. Además, que lleve el control de sus documentos. A pedido del equipo, se **rediseñó la interfaz** siguiendo la imagen de referencia: barra lateral azul marino, banner, tarjetas con íconos y anillo de progreso.

#### Qué se hizo
**Parte A – Lógica de requisitos (`Services/RequirementEngine.cs`)**
- `CalculateAge(birthDate, today)`: edad cumplida (resta 1 si todavía no cumplió años este año).
- `Applies(requirement, profile, today)`: `Always` → sí; `OnlyMinors` → solo si la edad es < 18 (sin fecha de nacimiento no se muestra, y el checklist avisa que falta ese dato); `OnlyIfPreviousRefusal` → si marcó rechazo previo; `OnlyIfPlansToWork` → si planea trabajar. Solo requisitos **activos**.
- `GetApplicable(...)`: filtra y ordena por etapa y orden.
- `ChecklistSnapshot`: la "foto" del checklist de un usuario (perfil + requisitos que le aplican + ids completados), con `Percent()`, `CompletedCount()` y `TotalCount()` globales o por etapa. La usan el Checklist, los Documentos y el Dashboard, así el % se calcula **igual en todas partes**.

**Parte B – Checklist ("Mi plan de viaje", `ChecklistController`)**
- Pestañas **Antes del viaje / Después de llegar** con contador (2/4).
- Por requisito: título, descripción, "Obligatorio/Opcional", motivo si es condicional ("Aplica porque planeas trabajar") e insignia de verificación con enlace a la fuente (`target="_blank" rel="noopener noreferrer"`).
- Casilla = formulario POST con token. `Toggle` crea o actualiza `UserRequirementProgress` (clave compuesta) con el `UserId` del claim. **Solo acepta requisitos que le aplican al usuario**; si no, 404. Vuelve a la misma pestaña y al mismo requisito (`#req-5`).
- Anillo de progreso global y barras por etapa. El **% real** se muestra en el dashboard.

**Parte C – Documentos (`DocumentsController`)**
- Listado propio con contadores (Pendientes / En proceso / Listos), crear, editar y eliminar. **Solo metadatos**, sin subir archivos.
- El requisito vinculado debe ser uno del checklist del usuario.
- **"Generar sugeridos desde mi checklist"**: crea un documento Pendiente por cada requisito aplicable que aún no tenga uno. No duplica; si ya están todos, avisa.
- Todas las consultas filtran por `UserId`: un documento ajeno da 404.

**Parte D – Rediseño visual**
- **Layout con sesión**: barra lateral azul marino con logo, íconos y el ítem activo resaltado en azul; "Cerrar Sesión" abajo. Barra superior con el título de la página y un menú de usuario con avatar de iniciales. En celular, la barra lateral se abre con ☰ (offcanvas de Bootstrap). Pie con la banda "Ruta Europa – Caminando juntos hacia nuevas oportunidades" y el aviso legal.
- **Menú del estudiante**: Inicio, Mi Perfil, Mi Plan de Viaje, Mis Documentos, Presupuesto, Mis Presupuestos, Contacto. **Menú del Admin**: Panel, Cursos, Servicios, Costos, Requisitos, Fuentes oficiales, Tipo de cambio, Usuarios.
- **Dashboard** como en la imagen: banner "Tu sueño de estudiar en Irlanda, más cerca que nunca" con ilustración propia (puente-arpa, edificios y río en SVG), 4 accesos rápidos con burbujas de color, "Tu progreso" (anillo + 4 pasos: cuenta, perfil, presupuesto, plan de viaje), último presupuesto (pagos y fondos separados) + documentos por terminar, y "¿Necesitas ayuda?".
- **Portada pública** con el mismo banner y tarjetas.
- Íconos SVG propios en `_Icon.cshtml` (estilo Feather, MIT), **sin instalar librerías**. Anillo de progreso hecho solo con CSS (`conic-gradient`).
- `site.css` reescrito con la paleta (azul marino, verde Irlanda, azul de "activo") y tarjetas, tablas y títulos uniformes en todas las páginas.

#### Archivos creados/modificados

| Archivo | Acción | Para qué sirve |
|---|---|---|
| `Services/RequirementEngine.cs` | Creado | `RequirementEngine` (reglas) + `ChecklistSnapshot` (datos y %) |
| `Controllers/ChecklistController.cs` | Creado | Index (pestañas) y Toggle (POST) |
| `Controllers/DocumentsController.cs` | Creado | CRUD propio + GenerateSuggested |
| `Models/ViewModels/DocumentFormViewModel.cs` | Creado | Formulario de documento (sin UserId) |
| `Models/ViewModels/DashboardViewModel.cs`, `Controllers/DashboardController.cs` | Modificados | % de checklist real, documentos, pasos del progreso |
| `Views/Checklist/Index.cshtml` | Creado | Plan de viaje |
| `Views/Documents/*` | Creados | Index, Create, Edit, Delete, `_Form` |
| `Views/Shared/_Layout.cshtml` | Reescrito | Barra lateral + barra superior + pie |
| `Views/Shared/_Icon.cshtml`, `_BrandLogo.cshtml`, `_HeroArt.cshtml`, `_ProgressRing.cshtml`, `_DocumentStatus.cshtml`, `_Alerts.cshtml` | Creados | Piezas visuales reutilizables |
| `Views/Dashboard/Index.cshtml`, `Views/Home/Index.cshtml` | Reescritos | Dashboard y portada nuevos |
| `wwwroot/css/site.css` | Reescrito | Sistema visual |
| 22 vistas existentes | Modificadas | Título `page-title` uniforme |

No hubo migración: las tablas `UserRequirementProgress` y `UserDocuments` existían desde el Sprint 1.

#### Comandos ejecutados
```powershell
# VS tenía la app abierta (RutaEuropa.exe hijo de VsDebugConsole.exe): igual que en el Sprint 4,
# compilación en otra carpeta y pruebas en el puerto 5080.
dotnet build RutaEuropa.csproj --no-incremental -o <scratchpad>\build   # 0 errores, 0 advertencias
dotnet <scratchpad>\build\RutaEuropa.dll --urls http://localhost:5080 --contentRoot <proyecto>
sqllocaldb info MSSQLLocalDB                                            # En ejecución
sqlcmd -S "(localdb)\MSSQLLocalDB" -d DBRutaEuropa -Q "..."             # limpieza de datos de prueba y conteos
```

#### Decisiones y por qué
- **El motor de requisitos no toca la BD**: recibe los requisitos y el perfil y devuelve la lista. Así es fácil de explicar y de probar con distintos perfiles.
- **Sin fecha de nacimiento no se muestran los requisitos para menores**, pero el checklist pide completar ese dato (mejor avisar que adivinar).
- **Toggle valida que el requisito le aplique al usuario**: no se puede marcar progreso en requisitos ajenos a tu perfil ni desactivados.
- **Si el perfil cambia**, el progreso guardado no se borra: si el requisito vuelve a aplicar, aparece marcado otra vez.
- **Documentos sí se borran de verdad**: son datos del propio estudiante y nadie más los usa (a diferencia del catálogo).
- **Íconos y dibujos en SVG propio** en lugar de una librería o fotos: cero paquetes nuevos (regla del proyecto) y sin problemas de derechos de autor.
- **Elementos de la imagen que no se copiaron**: el buscador y la campana de notificaciones no tendrían función real todavía; "Comunidad" está fuera del alcance. "Novedades" se reemplazó por "Tu último presupuesto", que sí tiene datos reales.

#### Cómo comprobar que funciona
1. Entrar como `estudiante@rutaeuropa.test` / `Estudiante123!` → dashboard nuevo con banner, accesos rápidos y "Tu progreso".
2. **Mi Plan de Viaje** → pestañas con 4 + 4 requisitos (adulto que planea trabajar). Marcar "Pasaporte vigente" → se tacha y sube el %.
3. **Mi Perfil → Editar**: fecha de nacimiento 2012, marcar "rechazo de visa" y desmarcar "trabajar" → el plan muestra "Autorización de viaje para menores" y "Explicación del rechazo", y desaparece "Número de identificación para trabajar".
4. **Mis Documentos → Generar sugeridos** → un documento por requisito. Editar uno a "Listo".
5. Salir y volver a entrar → el progreso sigue igual.
6. Achicar la ventana (celular) → aparece ☰ y el menú se desliza.

**Resultado real obtenido** (pruebas en el puerto 5080):

| # | Prueba | Resultado |
|---|---|---|
| 1 | Perfil A (adulto 2001, sin rechazo, planea trabajar) | 8 requisitos: 4 antes + 4 después (incluye "trabajar") ✔ |
| 2 | Perfil B (2012 = menor, con rechazo, no trabaja) | 9 requisitos: +menores, +rechazo, −trabajar ✔ |
| 3 | Marcar 2 requisitos | 2/8 = 25% en el checklist y en el dashboard ✔ |
| 4 | Toggle de un requisito que no aplica (id 10 con perfil B) | **404** ✔ |
| 5 | Toggle sin token | **400** ✔ |
| 6 | Cerrar sesión y volver a entrar | Sigue en 2/8 (persistió) ✔ |
| 7 | Generar sugeridos / repetir | 8 creados / "Ya tienes un documento para cada requisito" ✔ |
| 8 | Editar documento a Listo + notas | Guardado ✔ |
| 9 | Vincular un requisito fuera del checklist | "Elige un requisito de tu checklist." ✔ |
| 10 | Nombre de 1 letra | Mensaje de validación ✔ |
| 11 | Admin abre `/Documents/Edit/1`, `/Documents/Delete/1` y POST Delete del estudiante | **404** en los 3 ✔ |
| 12 | Admin → Eliminar requisito "Pasaporte" (ya usado en el checklist) | La pantalla avisa "en uso" → se desactivaría ✔ |
| 13 | Diseño en escritorio (1024 px) y celular (375 px) | Barra lateral / menú ☰ deslizable ✔ |

Al terminar se **borraron los documentos y el progreso de prueba** del estudiante demo y se restauró su perfil (2001, sin rechazo, planea trabajar). Conteo final: Users 2 · Documentos 0 · Progreso 0 · Requisitos activos 10.

#### Errores encontrados y cómo se resolvieron
- **La ilustración del banner tenía un corte brusco a la izquierda**: el degradado estaba dentro del SVG, y con `preserveAspectRatio="slice"` esa parte quedaba recortada. Se usó `mask-image` de CSS sobre el contenedor.
- **Las 3 tarjetas inferiores del dashboard quedaban apretadas** a 1024 px (la barra lateral ocupa 250 px). Ahora van en 2 + 1 hasta pantallas muy anchas (`col-md-6 col-xxl-4`).
- **Clases de Bootstrap inexistentes** (`text-bg-danger-subtle`): en 5.3 son `bg-danger-subtle` + `text-danger-emphasis`. Se corrigieron.

#### Pendientes / deuda técnica
- ~~"Contacto" del menú y "Contactar un asesor" dan 404~~ → resuelto en el Sprint 6.
- Si el Admin desactiva un requisito, el progreso del estudiante en él se conserva, pero ya no cuenta para el %.

---

### Sprint 6 — Integración de módulos
**Fechas (cronograma):** 3-dic → 4-dic · **Responsables:** Ambos

#### Objetivo
Unir todos los módulos en un recorrido completo sin errores: visitante → registro → perfil → presupuesto → plan de viaje → documentos → contacto con el asesor → el Admin atiende. Además, revisar enlaces, estados vacíos, páginas de error y seguridad.

#### Qué se hizo
- **Contacto con un asesor (`AdvisorRequestsController`)**
  - Estudiante (`/AdvisorRequests/Create`): formulario con **nombre, correo y teléfono precargados** (de la cookie y del perfil) y la lista "Mis solicitudes" con su estado (🕒 En espera / ✅ Atendida). Solo para usuarios con sesión.
  - Admin (`/AdvisorRequests`, `[Authorize(Roles="Admin")]` en esas acciones): tarjetas con nombre, correo (enlace `mailto:`), teléfono y mensaje; filtro Nuevas/Atendidas/Todas; botón **"Marcar atendida"** (POST). Nuevo ítem "Solicitudes" en el menú Admin y tarjeta en el panel.
- **Dashboard final**: % de perfil, % de plan de viaje, último presupuesto (pagos y fondos separados), documentos por terminar y estado de las consultas al asesor ("Tienes 1 consulta esperando respuesta").
- **Páginas de error amigables**: `UseStatusCodePagesWithReExecute` → `/Home/Status?code=…` con textos en español para 404, 400 y 403 (la URL no cambia). La página 500 (`Error.cshtml`) se tradujo y rediseñó. "Acceso denegado" ahora lleva al Admin a su panel y al estudiante a su inicio.
- **Redirecciones por rol**: si el Admin entra a `/Dashboard` (por ejemplo, desde la portada), va a `/Admin`.
- **Datos de demostración** (`DbSeeder.SeedDemoDataAsync`, idempotente):
  - **Lucía Demo** (`estudiante2@rutaeuropa.test`): 16 años (fecha relativa a hoy), con rechazo de visa previo y perfil al 100%. Su plan de viaje muestra los requisitos de menores y de rechazo: sirve para mostrar en vivo que el checklist cambia según el perfil.
  - Una solicitud de ejemplo del estudiante demo ("EJEMPLO: …"), para mostrar cómo la atiende el Admin.

#### Revisión de seguridad (controlador por controlador)

| Controlador | Protección de la clase | POST con antiforgery | ¿Puede tocar datos ajenos cambiando un id? |
|---|---|---|---|
| `HomeController` | Público (portada, aviso legal, errores) | — (no tiene POST) | No maneja datos |
| `AccessController` | Público (login, registro) | 3/3 | El rol lo pone el servidor; ReturnUrl solo local |
| `DashboardController` | `[Authorize]` | — | No: todo filtra por el UserId del claim |
| `ProfileController` | `[Authorize]` | 1/1 | No: sin id en la ruta, usa el claim |
| `BudgetController` | `[Authorize]` | 2/2 | No: Details/CSV buscan id **y** UserId → 404 |
| `ChecklistController` | `[Authorize]` | 1/1 | No: Toggle usa el claim y valida que el requisito aplique |
| `DocumentsController` | `[Authorize]` | 4/4 | No: todas las consultas filtran por UserId → 404 |
| `AdvisorRequestsController` | `[Authorize]` + `Roles="Admin"` en Index/MarkAttended | 2/2 | No: el estudiante solo ve las suyas; el UserId sale del claim |
| `AdminController` y los 5 CRUD del catálogo | `[Authorize(Roles="Admin")]` | 2/2 · 3/3 · 3/3 · 3/3 · 3/3 · 3/3 | Son datos de la agencia; solo el Admin los toca |

Mejoras de seguridad agregadas en este sprint:
- **Red de seguridad antiforgery global** (`AutoValidateAntiforgeryTokenAttribute` en `Program.cs`): aunque alguien olvide `[ValidateAntiForgeryToken]` en una acción nueva, todo POST exige el token.
- **Cuentas desactivadas pierden la sesión al instante** (`OnValidatePrincipal`): en cada petición se comprueba que el usuario siga activo; si no, se cierra su sesión. Antes la cookie seguía valiendo hasta 60 minutos (pendiente del Sprint 4).
- **Sin secretos en el repositorio**: `appsettings.json` solo tiene la cadena de LocalDB con autenticación de Windows (sin usuario ni contraseña). Las únicas contraseñas son las de los usuarios demo, documentadas como SOLO DESARROLLO y guardadas con hash.

#### Archivos creados/modificados

| Archivo | Acción | Para qué sirve |
|---|---|---|
| `Controllers/AdvisorRequestsController.cs` | Creado | Contacto (estudiante) y listado/atender (Admin) |
| `Models/ViewModels/AdvisorRequestViewModels.cs` | Creado | Formulario (sin UserId ni Status) + página con "Mis solicitudes" |
| `Views/AdvisorRequests/Create.cshtml`, `Index.cshtml` | Creados | Pantallas del estudiante y del Admin |
| `Controllers/HomeController.cs` | Modificado | Acción `Status(code)` para errores |
| `Views/Home/Status.cshtml`, `Views/Shared/Error.cshtml`, `Views/Access/Denied.cshtml` | Creado/Reescritos | Errores 404/400/403/500 en español |
| `Program.cs` | Modificado | Páginas de error, antiforgery global y validación de cuenta activa |
| `Controllers/DashboardController.cs`, `Models/ViewModels/DashboardViewModel.cs`, `Views/Dashboard/Index.cshtml` | Modificados | Admin → panel; estado de consultas al asesor |
| `Views/Admin/Index.cshtml`, `Views/Shared/_Layout.cshtml` | Modificados | Tarjeta y menú "Solicitudes" |
| `Data/DbSeeder.cs` | Modificado | Lucía Demo + solicitud de ejemplo |
| `wwwroot/css/site.css` | Modificado | Estilo del número de error |

#### Comandos ejecutados
```powershell
dotnet build RutaEuropa.csproj --no-incremental -o <scratchpad>\build   # 0 errores, 0 advertencias (VS tenía la app abierta)
dotnet <scratchpad>\build\RutaEuropa.dll --urls http://localhost:5080 --contentRoot <proyecto>
sqllocaldb info MSSQLLocalDB                                            # En ejecución
sqlcmd -S "(localdb)\MSSQLLocalDB" -d DBRutaEuropa -Q "..."             # limpieza del usuario de prueba y conteos
```

#### Decisiones y por qué
- **Contacto solo con sesión**: así cada consulta queda ligada a una cuenta real y el estudiante ve sus respuestas. El modelo admite `UserId` nulo por si más adelante se abre a visitantes.
- **El formulario no tiene UserId ni Status**: los pone el servidor. Una consulta siempre nace "Nueva" y solo el Admin la marca atendida.
- **El listado del Admin ordena las nuevas primero y, dentro de cada grupo, las más antiguas**: es el orden en que conviene atenderlas.
- **`Status` y no `StatusCode`** como nombre de la acción de errores: `Controller` ya tiene un método `StatusCode()` y ocultarlo genera una advertencia.
- **Validar la cuenta en cada petición** cuesta una consulta pequeña por página, pero cierra el hueco de seguridad del Sprint 4. Para un proyecto de este tamaño, la seguridad vale más que ese costo.
- **Elementos de la imagen que siguen fuera**: buscador y notificaciones (no hay una función real que mostrar).

#### Cómo comprobar que funciona (recorrido completo)
1. Como visitante: abrir `/Dashboard` → pide iniciar sesión. Abrir `/esto/no/existe` → página **404** en español.
2. **Registrarse** → entrar → completar el **perfil** → **Presupuesto**: calcular y guardar → **Mi Plan de Viaje**: marcar un requisito → **Mis Documentos**: generar sugeridos.
3. **Contacto**: el nombre, correo y teléfono ya vienen llenos. Enviar la consulta → aparece en "Mis solicitudes" como 🕒 En espera. El Inicio dice "Tienes 1 consulta esperando respuesta".
4. Salir → entrar como Admin → **Solicitudes** → la consulta está en "Nuevas" → **Marcar atendida**.
5. Volver como estudiante → la consulta figura ✅ Atendida.
6. Entrar como `estudiante2@rutaeuropa.test` / `Estudiante123!` → su plan de viaje incluye "Autorización de viaje para menores" y "Explicación del rechazo de visa previo".

**Resultado real obtenido** (recorrido automático en el puerto 5080):

| # | Paso | Resultado |
|---|---|---|
| 1 | Visitante → `/Dashboard` y `/AdvisorRequests/Create` | Redirige al login ✔ |
| 2 | `/esto/no/existe` y `/Budget/Details/9999` | **404** con página amigable en español ✔ |
| 3 | Registro + login | "¡Cuenta creada!" → `/Dashboard`, progreso 25% (1 de 4 pasos) ✔ |
| 4 | Perfil completo | Guardado, 100% ✔ |
| 5 | Presupuesto (precargado curso 1 y 16 semanas + Asesoría) | Guardado: **€ 9,080.00** pagos / **€ 4,000.00** fondos (coincide con el cálculo a mano) ✔ |
| 6 | Checklist + documentos sugeridos | 1 marcado; 7 documentos creados ✔ |
| 7 | Contacto: precarga / mensaje de 4 letras / mensaje válido | Nombre, correo y teléfono precargados / error de longitud / "¡Tu consulta fue enviada!" ✔ |
| 8 | Dashboard final | 75% (3 de 4 pasos), presupuesto, 7 documentos por terminar, "1 consulta esperando respuesta" ✔ |
| 9 | Admin: `/Dashboard` | Redirige a `/Admin` ✔ |
| 10 | Admin: Solicitudes → Marcar atendida | Pasa a "Atendidas" ✔ |
| 11 | Admin desactiva la cuenta **mientras el estudiante tiene la sesión abierta** (otra pestaña) | La siguiente petición del estudiante va al login ✔ |
| 12 | Student → `/AdvisorRequests` y POST `MarkAttended/1` | **Acceso denegado** ✔ |
| 13 | Lucía Demo (16 años, con rechazo) | 9 requisitos, incluye menores y rechazo; perfil al 100% ✔ |

Al terminar se **borró el usuario del recorrido** y su consulta. Se conservan los datos demo del seeder. Conteo final: Users 3 (admin, estudiante, estudiante2) · Solicitudes 1 (la de ejemplo) · Documentos 0.

#### Errores encontrados y cómo se resolvieron
- **El Admin veía un "dashboard de estudiante" vacío** si entraba a `/Dashboard` (por ejemplo, con "Ir a mi inicio" de la portada). Ahora se le redirige a su panel.
- **"Acceso denegado" mandaba al Admin a `/Dashboard`**: ahora el botón depende del rol.
- **"No veo ningún cambio" desde Visual Studio.** *Causa:* `Models/BudgetEstimate.cs` tenía un **punto suelto** al inicio (`.using System...`), escrito sin querer en el editor de VS. El proyecto no compilaba y VS ejecutaba la **última versión que sí compiló** (`bin\` era de las 09:36, antes de los Sprints 4–6). El asistente no lo notó porque compilaba en otra carpeta (`-o`) mientras VS tenía la app abierta, y esas compilaciones fueron anteriores al punto. *Solución:* se quitó el punto, se compiló en la carpeta real (`bin\` actualizado) y se probó la app real con el perfil `http` en el puerto 5073: **64 de 64 pruebas OK** (visitante, estudiante, Admin, Lucía y seguridad). Después se borraron los datos de prueba. *Lección:* si VS muestra "Hubo errores de compilación. ¿Desea ejecutar la última compilación correcta?", hay que responder **No** y mirar la **Lista de errores**: si se responde "Sí", se ve la versión vieja.
- **LocalDB apareció "Detenido"** al cerrar el sprint (se apaga solo cuando nadie lo usa durante un rato). Se volvió a encender desde la terminal del usuario (no desde la consola aislada), así Visual Studio puede usarlo.

#### Pendientes / deuda técnica
- Responder al estudiante sigue siendo por correo o teléfono, fuera del sistema (no hay chat ni notificaciones: fuera de alcance).
- Si el Admin desactiva un requisito, el progreso del estudiante en él se conserva, pero ya no cuenta para el %.

---

### Mejoras del equipo — Bloque 1: correcciones del perfil y confirmación al salir
**Fecha:** 30-nov · **Origen:** lista de correcciones y propuestas del equipo (Stif y Franz) antes del Sprint 7

#### Objetivo
Aplicar las correcciones 1 a 4 del perfil y la propuesta "confirmación para el cierre de sesión". Antes se hizo un **commit de seguridad** de los Sprints 3–6 (`60f205b`), que estaban sin commit.

#### Plan aprobado para la lista del equipo
| Bloque | Contenido | Estado |
|---|---|---|
| 1 | Correcciones 1–4 (prefijo con bandera, mayor de 18, fecha de inicio clara, semanas mínimas para trabajar) + confirmación al salir | ✅ este bloque |
| 2 | Corrección 5: unir checklist y documentos, con subida de archivos y revisión del Admin | ✅ terminado |
| 3 | Chat con el asesor (actualización cada 5 s) + notificaciones dentro de la app | ✅ terminado |
| 4 | **Cambiado por el equipo:** rol Asesor propio + panel general del Admin + auditoría | ✅ terminado |
| — | Verificación biométrica | **Trabajo futuro**: necesita WebAuthn/passkeys (paquete fuera de la lista y mucho JavaScript). Alternativa barata propuesta: volver a pedir la contraseña en acciones críticas. |

#### Qué se hizo
- **Prefijo telefónico con bandera.** Nuevo campo `StudentProfile.PhonePrefix` (migración `AddPhonePrefix`). En "Editar perfil" hay una lista desplegable de Bootstrap con 12 países y su bandera; Bolivia (+591) va por defecto. El número se guarda **sin** el prefijo. Las banderas son SVG propios (`_Flag.cshtml`), porque **Windows no muestra los emojis de banderas** (aparecen como "BO", "IE").
- **Solo mayores de 18 años.** Se valida en el **registro** (ahora pide fecha de nacimiento) y en el **perfil**. El calendario tampoco deja elegir una fecha posterior a "hoy − 18 años" (atributo `max`). El requisito "Autorización de viaje para menores" se **desactivó** (no se borró) y la demo **Lucía pasó a tener 22 años**.
- **Fecha de inicio más clara.** "Fecha deseada de inicio" ahora se llama **"Fecha en que quieres empezar tu curso"**, con la ayuda "primer día de clases; tu viaje debería ser unos días antes". Además no puede estar en el pasado.
- **Semanas mínimas para trabajar.** Nuevo valor configurable `MinWeeksForWorkPermission` en `AppSettings`, que el Admin edita en **Configuración** (antes "Tipo de cambio"). Su valor inicial, 25, va marcado **EJEMPLO – SIN VERIFICAR**, con enlace a irishimmigration.ie. Si el estudiante marca "Planeo trabajar" con menos semanas, ve un **aviso** (no un bloqueo) en vivo mientras edita, al guardar, en "Mi perfil" y en la calculadora.
- **Confirmación al cerrar sesión.** Los dos botones "Cerrar sesión" abren una ventana de Bootstrap ("¿Cerrar sesión?"). El POST con token antiforgery está dentro de esa ventana.

#### Archivos creados/modificados
| Archivo | Acción | Para qué sirve |
|---|---|---|
| `Services/PhoneCountries.cs` | Creado | Lista de países (ISO, nombre, prefijo), validación y separación de teléfonos antiguos |
| `Services/WorkPermissionRule.cs` | Creado | Lee las semanas mínimas de AppSettings, decide si hay que avisar y arma el texto del aviso |
| `Views/Shared/_Flag.cshtml` | Creado | Banderas simplificadas en SVG (30×20) |
| `Models/StudentProfile.cs` | Modificado | Campo `PhonePrefix`; `Phone` sin prefijo; nombre nuevo de la fecha de inicio |
| `Models/ViewModels/ProfileViewModel.cs` | Modificado | Prefijo, mayor de 18, fecha de inicio no pasada, semanas mínimas para el aviso |
| `Models/ViewModels/RegisterViewModel.cs` | Modificado | Fecha de nacimiento obligatoria y mayor de 18 (`IValidatableObject`) |
| `Models/ViewModels/AdminViewModels.cs` | Modificado | `MinWeeksForWorkPermission` en la configuración |
| `Controllers/ProfileController.cs` | Modificado | Guarda el prefijo, separa teléfonos antiguos y avisa por las semanas |
| `Controllers/AccessController.cs` | Modificado | El registro guarda la fecha de nacimiento en el perfil |
| `Controllers/AdminController.cs` | Modificado | Lee y guarda las semanas mínimas |
| `Controllers/BudgetController.cs` | Modificado | Aviso de semanas en la calculadora |
| `Views/Profile/Edit.cshtml`, `Index.cshtml` | Modificados | Lista con banderas, ayudas, aviso en vivo (JS) y teléfono con bandera |
| `Views/Access/Register.cshtml` | Modificado | Campo de fecha de nacimiento |
| `Views/Admin/Settings.cshtml` | Reescrito | Página "Configuración" con dos tarjetas: tipo de cambio y permiso de trabajo |
| `Views/Budget/Index.cshtml` | Modificado | Muestra el aviso de semanas |
| `Views/Shared/_Layout.cshtml` | Modificado | Ventana de confirmación al salir; el menú dice "Configuración" |
| `Data/DbSeeder.cs` | Modificado | Lucía adulta y que planea trabajar; requisito de menores inactivo; ajustes idempotentes para BD existentes |
| `wwwroot/css/site.css` | Modificado | Estilo de la lista de prefijos y de las banderas |
| `Migrations/20261201025222_AddPhonePrefix.cs` | Generado | `ALTER TABLE StudentProfiles ADD PhonePrefix nvarchar(5) NULL` |

#### Comandos ejecutados
```powershell
git add -A ; git commit -m "Sprints 3-6: ..."     # commit de seguridad 60f205b
dotnet build -o <scratchpad>\build                # tras cada paso: 0 errores, 0 advertencias
dotnet ef migrations add AddPhonePrefix            # nueva columna PhonePrefix
dotnet ef database update                          # en la TERMINAL DEL USUARIO (no en la consola aislada)
dotnet run --launch-profile http                   # en la terminal del usuario, http://localhost:5073
bash test_block1.sh                                # pruebas HTTP con curl
```

#### Decisiones y por qué
- **Aviso y no bloqueo para las semanas.** La decisión es del estudiante: el sistema le **informa** de la consecuencia, pero no le impide guardar.
- **El 25 no está escrito en el código como dato oficial.** Vive en `AppSettings` y lo edita el Admin. La pantalla dice "EJEMPLO – SIN VERIFICAR", con la fuente oficial. Así se respeta la regla de no inventar datos oficiales.
- **Desactivar y no borrar** el requisito de menores: el historial de quien lo tenía marcado se conserva y el Admin puede reactivarlo.
- **Ajustes "de política" en el seeder** (`ApplyPolicyUpdatesAsync`): hacen que la BD que ya existía en la PC reciba los mismos cambios que una BD nueva (Lucía adulta, requisito inactivo, teléfonos separados, valor de semanas). Son idempotentes.
- **La fecha de nacimiento se pide en el registro**: es la única forma de asegurar "mayor de 18" desde el principio, no solo cuando completa el perfil.

#### Cómo comprobar que funciona
1. Entrar como `estudiante2@rutaeuropa.test` / `Estudiante123!` (Lucía). En **Mi perfil** se ve el teléfono con la bandera boliviana y un aviso amarillo: "Elegiste 12 semanas y marcaste que planeas trabajar…".
2. **Editar perfil** → clic en el prefijo → aparecen 12 países con bandera. Elegir Irlanda: el botón cambia a la bandera irlandesa y +353.
3. Cambiar las semanas a 30 → el aviso amarillo desaparece en vivo. Volver a 12 → reaparece.
4. Poner una fecha de nacimiento de hace 17 años → "Debes ser mayor de 18 años para usar Ruta Europa.".
5. Clic en **Cerrar sesión** → ventana "¿Cerrar sesión?". "Cancelar" no hace nada; "Sí, cerrar sesión" sale.
6. **Registrarse** con fecha de nacimiento de hace 16 años → rechazado. Con 30 años → cuenta creada.
7. Como Admin → **Configuración** → tarjeta "Permiso de trabajo" con 25 y el aviso "EJEMPLO – SIN VERIFICAR".

**Resultado real obtenido (pruebas HTTP + navegador):**

| # | Prueba | Resultado |
|---|---|---|
| 1 | Perfil de Lucía: bandera, teléfono separado (+591 70000002), etiqueta nueva y aviso de semanas | ✔ |
| 2 | Formulario: 12 países, aviso en vivo, `max` de nacimiento = hoy − 18 años | ✔ |
| 3 | Perfil con 17 años | Rechazado: "Debes ser mayor de 18 años…" ✔ |
| 4 | Prefijo inventado (+999) | Rechazado: "Elige el prefijo de tu país." ✔ |
| 5 | Número con letras | Rechazado ✔ |
| 6 | Guardar con +353 | Se ve "+353 851234567" con la bandera irlandesa ✔ |
| 7 | Calculadora de Lucía (12 semanas) | Aviso visible ✔ |
| 8 | 25 semanas / 24 semanas | Sin aviso / con aviso ✔ |
| 9 | Requisito de menores en el checklist de Lucía | Ya no aparece ✔ |
| 10 | Ventana de confirmación al salir (navegador) | Aparece, "Cancelar" la cierra ✔ |
| 11 | Registro con 16 años | Rechazado ✔ |
| 12 | Registro con 30 años | Cuenta creada ✔ |
| 13 | Admin → Configuración | Campo con 25 + "EJEMPLO – SIN VERIFICAR" ✔ |
| 14 | Student → /Admin/Settings | Acceso denegado ✔ |

#### Errores encontrados y cómo se resolvieron
- **Dos "fallos" de la prueba automática que no eran de la app:** (1) Razor escribe el "+" como `&#x2B;` en el HTML (en pantalla se ve bien); (2) un aviso de TempData "sobrevivió" porque `curl` no guardaba la cookie al leer la página. Se corrigió el script y se repitió la prueba: todo OK.
- **El shell no aceptaba un script largo con comillas** (heredoc): se escribió el script en un archivo y se ejecutó desde ahí.

#### Pendientes / deuda técnica
- Bloques 2, 3 y 4 de la lista del equipo.
- En `/Requirements` el Admin aún puede crear requisitos con la condición "Solo menores". Ya no aplican a nadie: se deja así por si en el futuro se aceptan menores.
- En la BD local quedó la cuenta de prueba `adulto32507@rutaeuropa.test`, creada por las pruebas.

---

### Mejoras del equipo — Bloque 2: plan de viaje y documentos en uno, con revisión del asesor
**Fecha:** 30-nov · **Origen:** corrección 5 del equipo: "Mi plan de viaje y Mis documentos deberían estar en uno solo; si cumplo con *Pasaporte vigente* que pueda subir el PDF; queda pendiente hasta que el asesor verifique o lo rechace con un mensaje".

#### Objetivo
Que cada requisito se cumpla **con una prueba**. El estudiante sube el documento (PDF, JPG o PNG) y el requisito queda **En revisión**. El asesor (Admin) lo abre y lo **aprueba** o lo **rechaza con un mensaje**. Solo los aprobados cuentan para el avance.

#### Qué se hizo
- **Un solo módulo:** "Plan de viaje y documentos" (`/Checklist`). Se quitaron el menú "Mis documentos", su CRUD y sus vistas. `/Documents` ahora **redirige** al plan para no romper enlaces viejos.
- **Se acabó la casilla manual.** Cada requisito tiene un formulario para **subir o reemplazar** su documento y muestra su estado: 📄 Falta subir → ⏳ En revisión → ✅ Aprobado / ❌ Rechazado (con el mensaje del asesor, quién y cuándo).
- **Revisión del asesor:** nueva pantalla **"Revisar documentos"** (`/Reviews`, solo Admin) con filtros (En revisión, Rechazados, Aprobados, Todos). Cada documento se abre en otra pestaña y se aprueba con un clic o se rechaza con un mensaje **obligatorio**. El panel Admin avisa cuántos documentos esperan revisión.
- **Archivos seguros** (`Services/DocumentStorage.cs`): solo PDF, JPG o PNG de hasta 5 MB. Se revisa la **firma** del archivo (sus primeros bytes), no solo la extensión. Se guarda con un nombre aleatorio en `App_Data/uploads/{UserId}/`, **fuera de `wwwroot`**, y solo se puede abrir mediante un controlador que comprueba que eres el dueño (o el Admin). La carpeta está en `.gitignore`: los documentos personales nunca van al repositorio.
- **Reglas:** se puede reemplazar el archivo mientras está En revisión o Rechazado. Un documento **aprobado ya no se puede reemplazar**: el estudiante debe hablar con el asesor. No se puede aprobar ni rechazar dos veces.
- **Dashboard:** en lugar de "documentos por terminar" muestra rechazados por corregir, en revisión y por subir. El acceso rápido "Mis documentos" se convirtió en "Subir documentos".

#### Modelo de datos
- Nuevo enum `ReviewStatus`: `NotSubmitted = 0` (Falta subir), `Submitted = 1` (En revisión), `Approved = 2` (Aprobado), `Rejected = 3` (Rechazado).
- `UserRequirementProgress` gana `Status`, `OriginalFileName`, `StoredFileName`, `ContentType`, `FileSizeBytes`, `UploadedAt`, `ReviewedAt`, `ReviewerName` y `ReviewNote`. `IsCompleted` se conserva para el %, pero ahora solo es `true` cuando el documento está aprobado.
- Migración `AddDocumentReview`. Incluye un `UPDATE` que devuelve a "Falta subir" los checks que antes se marcaban **sin documento**, porque con la nueva regla no hay prueba de ellos.
- La tabla `UserDocuments` queda **en desuso**: no se borró, para no perder datos ni complicar la migración. Se puede eliminar más adelante.

#### Archivos creados/modificados
| Archivo | Acción | Para qué sirve |
|---|---|---|
| `Models/Enums/ReviewStatus.cs` | Creado | Estados del documento |
| `Models/UserRequirementProgress.cs` | Modificado | Datos del archivo y de la revisión |
| `Services/DocumentStorage.cs` | Creado | Validar (tipo, tamaño, firma), guardar, abrir y borrar archivos |
| `Services/RequirementEngine.cs` | Modificado | `ChecklistSnapshot` con el progreso de cada requisito; "completado" = aprobado |
| `Controllers/ChecklistController.cs` | Reescrito | `Upload` (subir o reemplazar) y `ViewFile` (ver el archivo propio); se quitó `Toggle` |
| `Controllers/ReviewsController.cs` | Creado | Lista, ver archivo, aprobar y rechazar (solo Admin) |
| `Controllers/DocumentsController.cs` | Reescrito | Solo redirige `/Documents` → `/Checklist` |
| `Views/Checklist/Index.cshtml` | Reescrito | Plan unificado con estado, archivo, mensaje del asesor y formulario de subida |
| `Views/Reviews/Index.cshtml` | Creado | Pantalla de revisión del asesor |
| `Views/Shared/_ReviewStatus.cshtml` | Creado | Insignia del estado |
| `Views/Documents/*`, `Models/ViewModels/DocumentFormViewModel.cs`, `Views/Shared/_DocumentStatus.cshtml` | Eliminados | El módulo separado ya no existe (siguen en el commit `60f205b`) |
| `Controllers/DashboardController.cs`, `Models/ViewModels/DashboardViewModel.cs`, `Views/Dashboard/Index.cshtml` | Modificados | Contadores nuevos de documentos |
| `Controllers/AdminController.cs`, `Models/ViewModels/AdminViewModels.cs`, `Views/Admin/Index.cshtml` | Modificados | Aviso "N documentos esperando tu revisión" |
| `Views/Shared/_Layout.cshtml` | Modificado | Menú: "Plan de Viaje y Documentos" (estudiante) y "Revisar documentos" (Admin) |
| `Program.cs` | Modificado | Registra `DocumentStorage` (`AddSingleton`) |
| `wwwroot/css/site.css` | Modificado | Indicador de estado (círculo) y caja del documento |
| `.gitignore` | Modificado | Ignora `RutaEuropa/App_Data/uploads/` |
| `Migrations/20261201031115_AddDocumentReview.cs` | Generado + editado | Columnas nuevas + `UPDATE` de los checks sin documento |

#### Comandos ejecutados
```powershell
dotnet build -o <scratchpad>\build                           # 0 errores, 0 advertencias
dotnet ef migrations add AddDocumentReview --configuration Release   # Release: VS tenía la app abierta y bloqueaba bin\Debug
dotnet ef database update --configuration Release              # en la terminal del usuario
dotnet <scratchpad>\build\RutaEuropa.dll --urls http://localhost:5080   # versión nueva en otro puerto (VS seguía en el 5073)
bash test_block2.sh                                            # pruebas HTTP con archivos reales y falsos
```

#### Decisiones y por qué
- **Se reutilizó `UserRequirementProgress` en vez de crear otra tabla:** ya tenía la clave (usuario, requisito) y es justamente "el avance de este usuario en este requisito". Un requisito tiene **un** documento vigente.
- **Fuera de `wwwroot`:** todo lo que está en `wwwroot` se puede abrir con su URL. Un pasaporte es un dato personal: solo se entrega por un controlador con `[Authorize]` que usa el UserId del claim (el estudiante) o el rol Admin.
- **Firma del archivo:** cambiar `virus.exe` por `virus.pdf` es fácil. Por eso se mira el contenido real: un PDF empieza por `%PDF` y un PNG por `\x89PNG`.
- **Nombre aleatorio (GUID):** evita choques entre archivos con el mismo nombre y que alguien use nombres como `../../archivo` para escribir en otra carpeta (*path traversal*).
- **Mensaje obligatorio al rechazar:** el estudiante tiene que saber qué corregir.
- **Un aprobado no se reemplaza:** si se pudiera, el estudiante cambiaría un documento ya verificado por otro sin revisar.

#### Cómo comprobar que funciona
1. Entrar como Lucía (`estudiante2@rutaeuropa.test` / `Estudiante123!`) → **Plan de viaje y documentos**. Ya no hay casillas: cada requisito tiene "Subir documento".
2. En **1. Pasaporte vigente** elegir un PDF y pulsar **Subir documento** → "Quedó en revisión", ⏳ En revisión y el nombre del archivo como enlace.
3. Probar con un `.txt` renombrado a `.pdf` → "El archivo no parece un PDF…".
4. Cerrar sesión, entrar como Admin → aviso "1 documento esperando tu revisión" → **Revisar documentos** → abrir el PDF → **Rechazar…** con un mensaje.
5. Volver como Lucía: se ve ❌ Rechazado con el mensaje. **Reemplazar** con otro archivo → vuelve a ⏳.
6. Como Admin → **Aprobar**. Como Lucía: ✅ Aprobado y el progreso sube.

**Resultado real obtenido (pruebas HTTP, puerto 5080):**
| # | Prueba | Resultado |
|---|---|---|
| 1 | Título unificado, formularios de subida, sin casillas, menú sin "Mis Documentos" | ✔ |
| 2 | `.pdf` falso / `.exe` / archivo de 6 MB | Los tres rechazados con su mensaje ✔ |
| 3 | PDF válido | En revisión; el dueño lo abre (200, `application/pdf`) ✔ |
| 4 | Seguridad: Student → `/Reviews` → Denied; otro estudiante → archivo ajeno → 404; visitante → Login; `/App_Data/uploads/` por URL → 404 | ✔ |
| 5 | Admin: aviso en el panel, documento en la lista, abre el archivo | ✔ |
| 6 | Rechazar sin mensaje | Exige el mensaje ✔ |
| 7 | Rechazar con mensaje | Lucía ve el rechazo y el mensaje, y el dashboard muestra "rechazado(s) por corregir" ✔ |
| 8 | Reemplazar con PNG | Vuelve a En revisión; el archivo viejo se borra del disco ✔ |
| 9 | Aprobar | Lucía ve "Aprobado por…" y el progreso pasa de 0 a **1 de 9** ✔ |
| 10 | Subir sobre un aprobado | Bloqueado con mensaje ✔ |
| 11 | Aprobar dos veces | "Ya no está pendiente" ✔ |
| 12 | `/Documents` | Redirige a `/Checklist` ✔ |
| 13 | Subir a un requisito que no le aplica | 404 ✔ |

Al terminar se borraron los datos de prueba (el registro y el archivo de Lucía).

#### Errores encontrados y cómo se resolvieron
- **`dotnet ef migrations add` falló con "Build failed"**: Visual Studio tenía la app abierta (`RutaEuropa.exe` hijo de `VsDebugConsole.exe`) y bloqueaba `bin\Debug`. *Solución:* generar y aplicar la migración con `--configuration Release`, que compila en `bin\Release`, sin cerrar la app del usuario.
- **Advertencia CS8602** (posible nulo) en la vista del checklist: se agregó la comprobación `progress != null`.
- **Un archivo pequeño se veía como "0 KB"**: ahora se redondea hacia arriba (mínimo 1 KB).

#### Pendientes / deuda técnica
- **Importante para probar en Visual Studio:** la app que estaba abierta en VS es la versión ANTERIOR. Hay que detenerla (■) y volver a pulsar la flecha verde.
- Tabla `UserDocuments` en desuso (se puede eliminar en una migración futura).
- El estudiante todavía no recibe un aviso cuando el asesor revisa su documento: llega con las **notificaciones** del bloque 3.

---

### Mejoras del equipo — Bloque 3: chat con el asesor y notificaciones
**Fecha:** 30-nov → 1-dic · **Origen:** propuestas del equipo "chat interno en vivo con el asesor" (prioridad ⭐) y "notificaciones para el estudiante".

#### Objetivo
Que el estudiante pueda **conversar con el asesor** dentro de la app, con mensajes que aparecen solos sin recargar, y que reciba **avisos** (campanita 🔔) cuando pase algo importante: el asesor le respondió, aprobó o rechazó un documento, o eligió pocas semanas queriendo trabajar.

#### Qué se hizo
- **Chat del estudiante** (`/Chat`, menú "Chat con mi Asesor"): una conversación por estudiante. Sus mensajes aparecen a la derecha (azul) y los del asesor a la izquierda. Enter envía y Shift+Enter hace un salto de línea. Hay un enlace al formulario de contacto del Sprint 6 ("¿Prefieres que te llamen?").
- **Bandeja del asesor** (`/Chat/Inbox`, menú Admin "Chat con estudiantes"): una fila por estudiante con el último mensaje y el contador de **sin leer**; las conversaciones con mensajes nuevos van primero. Se arma con LINQ `GroupBy` (como los reportes de clase). También se puede **iniciar** un chat con cualquier estudiante activo.
- **"En vivo" sin librerías (sondeo o *polling*):** la página pregunta cada 5 segundos a `/Chat/Poll?afterId=N` si hay mensajes con id mayor que el último mostrado. El servidor responde en **JSON** y el JavaScript agrega las burbujas usando `textContent`, nunca HTML.
- **Leído / sin leer:** al abrir la conversación (o cuando llegan mensajes por el sondeo) se marcan como leídos los mensajes del otro (`ReadAt`).
- **Notificaciones** (campanita en la barra superior para todos y página "Mis avisos"): contador de no leídos, los últimos 5 en un menú desplegable, "Marcar todos como leídos", y cada aviso lleva a su página. Se crean automáticamente cuando:
  - el asesor **responde** en el chat (`AddOnce`: varias respuestas seguidas generan un solo aviso mientras no lo lea);
  - el asesor **aprueba** o **rechaza** un documento (el rechazo incluye el motivo);
  - el estudiante guarda su perfil con **pocas semanas** queriendo trabajar.
- **Panel Admin:** aviso "Tienes N mensaje(s) de estudiantes sin leer". El botón de ayuda del dashboard del estudiante ahora abre el chat.
- **Seeder:** una conversación de EJEMPLO del estudiante demo (pregunta y respuesta) y su aviso, para la presentación.

#### Modelo de datos
| Entidad (tabla) | Campos | Relaciones | Al borrar |
|---|---|---|---|
| `AdvisorMessage` (AdvisorMessages) | AdvisorMessageId, StudentUserId, SenderUserId, IsFromAdvisor, Body (≤2000), SentAt, ReadAt? | N–1 User (dueño de la conversación) · N–1 User (remitente) | Cascade desde el estudiante · **NoAction** desde el remitente |
| `Notification` (Notifications) | NotificationId, UserId, Message (≤300), Url?, Kind, CreatedAt, IsRead | N–1 User | Cascade desde User |

Índices: `(StudentUserId, AdvisorMessageId)` para cargar rápido una conversación en orden y `(UserId, IsRead)` para contar avisos no leídos. Migración: `AddChatAndNotifications`.

#### Archivos creados/modificados
| Archivo | Acción | Para qué sirve |
|---|---|---|
| `Models/AdvisorMessage.cs`, `Models/Notification.cs` | Creados | Mensajes del chat y avisos |
| `Data/AppDbContext.cs` | Modificado | 2 DbSet + Fluent API (Cascade/NoAction, índices) |
| `Models/ViewModels/ChatViewModels.cs` | Creado | Conversación, mensaje (JSON) y bandeja |
| `Controllers/ChatController.cs` | Creado | Index/Send (estudiante), Inbox/Conversation/Reply (Admin), Poll (ambos) |
| `Controllers/NotificationsController.cs` | Creado | Lista, abrir (marca como leído) y marcar todos |
| `ViewComponents/NotificationBellViewComponent.cs` | Creado | Campanita con contador para el layout |
| `Services/Notifier.cs` | Creado | `Add` / `AddOnce` para crear avisos dentro del mismo guardado |
| `Views/Chat/Conversation.cshtml`, `Inbox.cshtml` | Creados | Pantallas del chat (con el JavaScript de sondeo) |
| `Views/Notifications/Index.cshtml`, `Views/Shared/Components/NotificationBell/Default.cshtml` | Creados | Página de avisos y menú de la campanita |
| `Controllers/ReviewsController.cs`, `ProfileController.cs` | Modificados | Crean avisos (aprobado/rechazado, semanas) |
| `Controllers/AdminController.cs`, `Models/ViewModels/AdminViewModels.cs`, `Views/Admin/Index.cshtml` | Modificados | Contador de mensajes sin leer |
| `Views/Shared/_Layout.cshtml` | Modificado | Campanita; menús "Chat con mi Asesor", "Avisos" y "Chat con estudiantes" |
| `Views/Dashboard/Index.cshtml` | Modificado | "Chatear con mi asesor" |
| `Data/DbSeeder.cs` | Modificado | Conversación y aviso de ejemplo |
| `wwwroot/css/site.css` | Modificado | Burbujas del chat y campanita |
| `Migrations/20261201035415_AddChatAndNotifications.cs` | Generado | Tablas e índices nuevos |

#### Comandos ejecutados
```powershell
dotnet build -o <scratchpad>\build                               # 0 errores, 0 advertencias
dotnet ef migrations add AddChatAndNotifications --configuration Release
dotnet ef database update --configuration Release                  # en la terminal del usuario (VS tenía la app abierta)
dotnet <scratchpad>\build\RutaEuropa.dll --urls http://localhost:5080
bash test_block3.sh                                                # pruebas HTTP + navegador
```

#### Decisiones y por qué
- **Sondeo cada 5 s en vez de SignalR:** SignalR (WebSockets) viene en el servidor, pero el cliente es una librería JavaScript externa, y la regla del proyecto es "sin librerías JS". El sondeo se explica en 5 líneas y para un chat con un asesor es suficiente. Lo malo: hace una petición cada 5 s por pestaña abierta, y por eso solo pide los mensajes **nuevos** (`afterId`).
- **Una conversación por estudiante** (no tickets): es lo más simple para el estudiante: "mi chat con la agencia".
- **El Admin es el asesor:** no se creó un rol nuevo (decisión aprobada).
- **El estudiante solo puede leer SU chat:** en `Poll` el parámetro `studentUserId` se **ignora** si no eres Admin y se usa el id del claim.
- **`textContent` en el JavaScript:** si alguien escribe `<script>`, se muestra como texto y no se ejecuta (se evita XSS). Razor también escapa el HTML al dibujar la página.
- **Avisos guardados junto con el cambio:** `Notifier.Add` no llama a `SaveChanges`; el aviso se guarda en la misma operación que la aprobación o la respuesta. Si una falla, no queda la otra a medias.
- **NoAction en el remitente:** SQL Server no permite dos caminos de borrado en cascada hacia la misma tabla (`Users`). Como los usuarios nunca se borran (se desactivan), no hay problema.

#### Cómo comprobar que funciona
1. Entrar como `estudiante@rutaeuropa.test` / `Estudiante123!` → la campanita muestra **1** ("Tu asesor te respondió en el chat.") → clic → lleva al **Chat** con la conversación de ejemplo.
2. Escribir "¿Cuándo empiezan las clases?" y pulsar Enter → aparece a la derecha.
3. En **otra ventana o en modo incógnito**, entrar como Admin → el panel avisa "1 mensaje sin leer" → **Chat con estudiantes** → abrir la conversación → responder.
4. Volver a la ventana del estudiante **sin recargar**: en menos de 5 segundos aparece la respuesta. La campanita muestra el aviso al cambiar de página.
5. Como Admin, rechazar un documento en **Revisar documentos** → el estudiante recibe el aviso con el motivo.

**Resultado real obtenido:**
| # | Prueba | Resultado |
|---|---|---|
| 1 | Chat del estudiante con la conversación de ejemplo, campanita con 1 aviso | ✔ |
| 2 | Mensaje con `<script>` | Se muestra como texto (escapado) ✔ |
| 3 | Mensaje vacío | "Escribe un mensaje antes de enviarlo." ✔ |
| 4 | Seguridad: Student → `/Chat/Inbox` y `/Chat/Conversation/4` → Denied; otro estudiante → `Poll` del chat ajeno → solo recibe el suyo (`[]`); visitante → Login; aviso de otro usuario → 404; Admin → `/Chat` de estudiante → Denied | ✔ |
| 5 | Admin: aviso de sin leer, bandeja con contador 1, puede iniciar conversación | ✔ |
| 6 | Abrir la conversación marca como leído (el contador desaparece) | ✔ |
| 7 | `Poll?afterId=3` devuelve solo las respuestas nuevas | ✔ |
| 8 | Dos respuestas seguidas → **un** aviso no leído (comprobado en la BD) | ✔ |
| 9 | Rechazo de documento → aviso con el motivo | ✔ |
| 10 | **Navegador:** mensaje con tildes ("Sí, ¿cuándo… Dublín?") se guarda bien; respuesta del asesor enviada desde otra sesión aparece sola en ~5 s sin recargar; menú de la campanita | ✔ |

Al terminar se borraron los mensajes, avisos y documentos de prueba (quedan la conversación y el aviso de ejemplo).

#### Errores encontrados y cómo se resolvieron
- **La página quedaba "corrida" hacia abajo con un espacio en blanco** al abrir el chat: `scrollIntoView()` y el ancla `#chat-end` desplazaban toda la página, no solo la caja de mensajes. *Solución:* bajar solo la caja (`box.scrollTop = box.scrollHeight`) y quitar el ancla de las redirecciones.
- **"S%ED" en lugar de "Sí" en las pruebas automáticas:** `curl` desde Git Bash enviaba las tildes en otra codificación (Latin-1). No es un error de la app: desde el navegador se guardan bien (comprobado). Esos mensajes de prueba se borraron.
- **La prueba contaba 2 avisos "Tu asesor te respondió"**, pero en la BD había **uno**: el texto aparecía dos veces en la página (en la campanita y en la lista).

#### Pendientes / deuda técnica
- El sondeo de 5 s solo actualiza el chat abierto; el número de la campanita se actualiza al cambiar de página.
- No hay avisos por correo (fuera de alcance).
- Bloque 4 (auditoría) y luego el Sprint 7 (pruebas funcionales).

---

### Mejoras del equipo — Bloque 4: rol Asesor, panel general del Admin y auditoría
**Fecha:** 1-dic · **Origen:** corrección del equipo: *"el asesor debería ser un rol nuevo; el admin debería encargarse de otras cosas; los mensajes deberían ir al asesor; el admin debería tener un dashboard para ver todo lo que pasa y un apartado de auditorías"*. Reemplaza la decisión anterior ("el Admin hace de asesor").

#### Objetivo
Separar responsabilidades en **tres roles** (cada uno ve solo lo suyo) y darle al Admin herramientas de **supervisión**: un panel general con números de todo el sistema y una **auditoría** de quién hizo qué y cuándo.

#### Quién hace qué
| Rol | Puede | No puede |
|---|---|---|
| **Student** | Perfil, presupuesto, plan de viaje y documentos, chat con su asesor, solicitudes de contacto, avisos | Nada del asesor ni del Admin |
| **Advisor** (nuevo) | Su panel (`/Advisor`), **chat con estudiantes**, **revisar documentos** (aprobar/rechazar), **solicitudes de contacto** | Catálogo, precios, configuración, usuarios, auditoría, pantallas del estudiante |
| **Admin** | **Panel general** (`/Admin`), **Auditoría** (`/Admin/Audit` + CSV), usuarios y **crear asesores**, catálogo (cursos, servicios, costos, requisitos, fuentes), configuración | Chat, revisar documentos, solicitudes (eso es del asesor). Ve solo **números** del trabajo de los asesores, no el contenido |

#### Qué se hizo
- **Rol `Advisor`** sembrado por el seeder, con la cuenta demo **Asesora Demo** (`asesor@rutaeuropa.test` / `Asesor123!`, SOLO DESARROLLO). Después de iniciar sesión, cada rol va a su inicio: Admin → `/Admin`, Asesor → `/Advisor`, Estudiante → `/Dashboard`.
- **Permisos:** `ChatController` (bandeja, conversación, responder), `ReviewsController` y la lista de `AdvisorRequests` pasan de `Roles = "Admin"` a `Roles = "Advisor"`. Las pantallas del estudiante (Profile, Budget, Checklist, Documents, formulario de contacto) ahora exigen `Roles = "Student"`.
- **Los mensajes van al asesor:** cuando un estudiante escribe en el chat, sube un documento o envía una solicitud, **todos los asesores activos** reciben un aviso en su campanita (`Notifier.AddForAdvisors`, sin repetir avisos no leídos).
- **Panel del asesor:** contadores (documentos por revisar, mensajes sin leer, solicitudes nuevas, estudiantes activos), los 5 documentos que más esperan y los estudiantes que esperan respuesta.
- **Panel general del Admin:** personas (estudiantes activos, asesores, nuevos en 7 días, inicios de sesión y fallidos), atención a estudiantes (documentos en revisión, aprobados y rechazados, mensajes sin leer, conversaciones, solicitudes), catálogo, **actividad reciente** (últimos 10 registros de auditoría) y alerta si hay 5 o más inicios de sesión fallidos en 7 días.
- **Auditoría:** tabla `AuditLogs` y servicio `Services/Auditor.cs`. Se registran: inicios de sesión (correctos, fallidos o de cuentas desactivadas), cierres de sesión, registros, perfil guardado, presupuesto guardado, documentos subidos o reemplazados, aprobaciones y rechazos, mensajes del chat (**sin el texto**), solicitudes enviadas y atendidas, cada alta, edición, desactivación o borrado del catálogo, cambios de configuración, activar o desactivar usuarios, creación de asesores y exportación de la auditoría. **Nunca se guardan contraseñas.**
- **Pantalla de auditoría:** filtros por área, rol, periodo (1, 7, 30 días o todo) y búsqueda de texto. Resumen por área (LINQ `GroupBy`), paginación de 50 en 50 y **Exportar CSV** (con BOM para que Excel muestre bien las tildes).
- **Crear asesores:** en "Usuarios y asesores" hay un botón **Crear asesor** (nombre, correo, contraseña inicial con hash). El rol lo asigna el servidor.
- **Datos existentes:** el mensaje de ejemplo que había respondido el Admin pasa a la Asesora Demo (ajuste idempotente del seeder).

#### Modelo de datos
| Entidad (tabla) | Campos | Relaciones |
|---|---|---|
| `AuditLog` (AuditLogs) | AuditLogId, CreatedAt, UserId?, UserName, Role, Category, Action (≤500) | **Sin FK** a propósito: el registro conserva una copia del nombre y del rol y no cambia aunque el usuario cambie o se desactive |

Índice por `CreatedAt` (para listar lo más reciente). Migración: `AddAuditLogs`. El rol `Advisor` es un dato (fila en `Rols`) que crea el seeder; no necesita migración.

#### Archivos creados/modificados
| Archivo | Acción | Para qué sirve |
|---|---|---|
| `Models/AuditLog.cs`, `Services/Auditor.cs` | Creados | Registro de auditoría y servicio para escribirlo |
| `Controllers/AdvisorController.cs`, `Views/Advisor/Index.cshtml` | Creados | Panel del asesor |
| `Models/ViewModels/RoleDashboardViewModels.cs` | Creado | VMs del panel del asesor, crear asesor y página de auditoría |
| `Controllers/AdminController.cs` | Modificado | Panel general, `Audit`, `AuditCsv`, `CreateAdvisor` |
| `Views/Admin/Index.cshtml` | Reescrito | Panel general con actividad reciente |
| `Views/Admin/Audit.cshtml`, `Views/Admin/CreateAdvisor.cshtml` | Creados | Auditoría y alta de asesores |
| `Views/Admin/Users.cshtml` | Reescrito | Insignia de rol (Admin, Asesor, Estudiante) y botón "Crear asesor" |
| `Data/DbSeeder.cs` | Modificado | Rol `Advisor`, Asesora Demo, chat de ejemplo respondido por la asesora |
| `Data/AppDbContext.cs` | Modificado | `DbSet<AuditLog>` + índice |
| `Controllers/ChatController.cs`, `ReviewsController.cs`, `AdvisorRequestsController.cs` | Modificados | Rol Advisor, auditoría y avisos a los asesores |
| `Controllers/ProfileController.cs`, `BudgetController.cs`, `ChecklistController.cs`, `DocumentsController.cs` | Modificados | Solo rol Student + auditoría |
| `Controllers/AccessController.cs`, `DashboardController.cs` | Modificados | Inicio según el rol + auditoría de acceso |
| `Controllers/Courses|OfficialSources|AgencyServices|CostItems|RequirementsController.cs` | Modificados | Auditoría de cada cambio del catálogo |
| `Services/Notifier.cs` | Modificado | `AddForAdvisors` |
| `Views/Shared/_Layout.cshtml`, `Views/Access/Denied.cshtml` | Modificados | Tres menús, etiqueta del rol e inicio según el rol |
| `Migrations/20261201…_AddAuditLogs.cs` | Generado | Tabla `AuditLogs` |

#### Comandos ejecutados
```powershell
dotnet build -o <scratchpad>\build                  # 0 errores, 0 advertencias
dotnet ef migrations add AddAuditLogs --configuration Release
dotnet ef database update ; dotnet run --launch-profile http   # en la terminal del usuario (VS cerrado), puerto 5073
bash test_block4.sh                                   # pruebas HTTP de los tres roles + navegador
```

#### Decisiones y por qué
- **Tres roles con `[Authorize(Roles = ...)]` por controlador:** es el mismo mecanismo de clase, solo que con un rol más. La regla es simple: **cada rol ve solo lo suyo**.
- **El Admin no lee chats ni documentos:** supervisa con números y con la auditoría. Es más respetuoso con los datos personales del estudiante.
- **Los mensajes van a todos los asesores** (no a uno asignado): para una agencia pequeña es lo más simple. Asignar un estudiante a un asesor concreto queda como trabajo futuro.
- **La auditoría sin FK y con copia del nombre:** un registro de auditoría no debe cambiar ni desaparecer.
- **No se guarda el texto del chat ni las contraseñas** en la auditoría: solo *qué* pasó, nunca datos sensibles.
- **Registro explícito (`Auditor.Add`) en cada acción**, en vez de algo automático y "mágico": así se ve en el código exactamente qué se registra y se puede explicar línea por línea.

#### Cómo comprobar que funciona
1. Entrar como `asesor@rutaeuropa.test` / `Asesor123!` → **Panel del asesor**. El menú tiene solo: Mi panel, Chat con estudiantes, Revisar documentos y Solicitudes de contacto.
2. Escribir a mano `/Courses` o `/Admin` → **Acceso denegado**.
3. En otra ventana, como estudiante, escribir en el chat → la asesora ve el aviso en la campanita y al estudiante en "Estudiantes esperando respuesta".
4. Entrar como `admin@rutaeuropa.test` → **Panel general** con personas, atención a estudiantes, catálogo y actividad reciente. Abrir `/Chat/Inbox` → **Acceso denegado**.
5. **Auditoría** → filtrar por área "Chat" o rol "Asesor", buscar "fallido", **Exportar CSV**.
6. **Usuarios y asesores** → **Crear asesor** → entrar con esa cuenta → va a `/Advisor`.

**Resultado real obtenido (pruebas HTTP en el puerto 5073 + navegador):**
| # | Prueba | Resultado |
|---|---|---|
| 1 | Inicio de sesión fallido | Queda en la auditoría y en la actividad reciente ✔ |
| 2 | Asesora: va a `/Advisor`; su menú solo tiene sus 4 opciones; no ve opciones del Admin | ✔ |
| 3 | Asesora → `/Chat/Inbox`, `/Reviews`, `/AdvisorRequests`, conversación: **200**. → `/Admin`, `/Admin/Audit`, `/Courses`, `/Admin/Users`, `/Checklist`, `/Profile`, `/Budget`, `/Chat` (del estudiante): **Denied** | ✔ |
| 4 | Admin: panel general (personas, asesores, catálogo, actividad); → `/Chat/Inbox`, `/Reviews`, `/AdvisorRequests`, `/Advisor`, `/Checklist`: **Denied** | ✔ |
| 5 | Estudiante → `/Advisor`, `/Admin/Audit`, `/Chat/Inbox`, `/Reviews`: **Denied** | ✔ |
| 6 | Mensaje del estudiante → aviso en la campanita de la asesora y aparece en "esperando respuesta"; la respuesta llega como "Asesor · Asesora Demo" | ✔ |
| 7 | Admin crea un asesor → aparece con la insignia "Asesor" y puede iniciar sesión (va a `/Advisor`); correo repetido rechazado | ✔ |
| 8 | Crear un curso → "Curso … creado." queda en la auditoría (área Catálogo) | ✔ |
| 9 | Auditoría: inicios de sesión, fallidos, chat, respuesta, creación de asesor; **no** contiene el texto del chat ni contraseñas; filtro Chat + Asesor; CSV (200, `text/csv`, cabecera `Fecha;Usuario;Rol;Área;Acción`) | ✔ |

Al terminar se borraron los datos de prueba: el curso y el asesor de prueba, los mensajes y avisos de prueba y los registros de auditoría de la prueba. La auditoría empieza vacía y se va llenando con el uso real.

#### Errores encontrados y cómo se resolvieron
- **Registros del catálogo que no se guardaban:** en Create/Edit el mensaje de éxito se arma *después* de `SaveChangesAsync`, así que un `Auditor.Add` ahí no se guardaba nunca. *Solución:* en los controladores del catálogo se usa `Auditor.LogAsync`, que guarda en el momento.
- **Script del seeder:** una de las sustituciones buscaba un texto en un orden distinto al del archivo. El script no escribe nada si algo falla, así que el archivo quedó intacto; se corrigió el ancla y se volvió a aplicar.
- **Pruebas automáticas:** el menú tiene atributos de CSS en sus etiquetas y los formularios del catálogo usan el prefijo `Course.`; se ajustaron las comprobaciones (no eran errores de la app).

#### Pendientes / deuda técnica
- Asignar cada estudiante a un asesor concreto (hoy todos los asesores ven todas las conversaciones).
- Auditoría: no se registra cada *lectura* (solo acciones que cambian algo, más los accesos).
- Verificación biométrica: trabajo futuro.

---

### Mejoras del equipo — Bloque 5: tipo de cambio en tiempo real, chat grupal de asesores y verificación biométrica
**Fecha:** 2-dic · **Origen:** pedidos del equipo: (1) *"el tipo de cambio en tiempo real, no estático: en Google dice 7 Bs por dólar, pero en Bolivia nadie te cambia a eso, todos cambian a 13 o más"*; (2) *"que el mensaje del estudiante cree un chat grupal con los asesores activos, como un grupo de WhatsApp; el asesor disponible responde, se ve quién respondió y todos ven el contexto"*; (3) *"verificación biométrica (huella) para el inicio de sesión y para que el admin o el asesor, al poner su dedo, tengan 30 minutos para hacer cambios"*.

#### 1) Tipo de cambio en tiempo real
- **Fuentes (verificadas el 2-dic con peticiones reales):** dólar paralelo = promedio compra/venta de **Binance P2P (USDT/BOB) vía la API pública de CriptoYa** (en ese momento 12,03–12,06 Bs); si falla, **Binance P2P directo** (mediana de los anuncios). **EUR→USD del Banco Central Europeo vía Frankfurter** (1,0856). Resultado: **1 € ≈ 13,08 Bs**.
- `Services/ExchangeRateService.cs` (HttpClient + `IMemoryCache`): caché de **10 minutos**; control de cordura (si una web devuelve un número absurdo, se descarta); si no hay internet usa el **último dato bueno** (24 h) o el **valor manual** del Admin. No se envía ningún dato de usuarios a esas webs.
- **Configuración del Admin:** modo **Automático (tiempo real)** o **Manual**; muestra la cotización en vivo. El valor manual queda como respaldo.
- **Calculadora y detalle de presupuesto:** debajo de los totales, "1 € ≈ Bs. 13,08 (1 USD ≈ Bs. 12,05 en el mercado paralelo · 1 € = 1,0856 USD) ● En tiempo real · Fuente… · actualizado…" y la aclaración de que es una referencia.
- *Decisión:* no se usa el tipo oficial (6,96) porque no refleja lo que el estudiante pagará realmente; tampoco se presenta el paralelo como oficial.

#### 2) Chat grupal de asesores con turnos
- El chat ya era una conversación por estudiante visible para todos los asesores; ahora se ve y se comporta como un **grupo**:
  - `User.IsOnDuty`: cada asesor **entra o sale de turno** desde su panel (auditado). Se siembran **3 asesores demo**: Asesora Demo y Carlos (en turno), Mariela (fuera de turno).
  - **Avisos:** `Notifier.AddForAdvisors` avisa a los asesores **en turno**; si no hay nadie en turno, avisa a todos para que el mensaje no se pierda.
  - **Estudiante:** encabezado "👥 Grupo: Tú + asesores" con avatar de iniciales, color por asesor y punto verde si está en turno; "N asesores en turno ahora" o "te responderán al iniciar su turno"; "Última respuesta: Carlos (hora)".
  - **Bandeja del asesor:** "⏳ Sin responder" y "Última respuesta: <asesor> · hora"; cualquiera puede abrir y responder con todo el contexto.
  - Cada mensaje del asesor muestra su avatar y color (también los que llegan por sondeo en JSON: `senderId`, `initials`).

#### 3) Verificación biométrica (WebAuthn / passkeys)
- **Qué es:** el estándar de las "llaves de acceso" (Google, Microsoft, bancos). El navegador pide al sistema operativo la **huella, el rostro, el PIN de Windows Hello o el celular (QR)**. La **huella nunca sale del dispositivo**: este guarda una llave privada; el servidor guarda la **llave pública** (`UserCredentials`) y comprueba la **firma** de un **desafío de un solo uso**.
- **Implementación sin paquetes nuevos:** `Services/WebAuthnService.cs` con `ECDsa`/`RSA`/`SHA256` de .NET. En el registro se usa `getPublicKey()` del navegador (llave en formato estándar SPKI), así no hace falta decodificar CBOR. Se comprueba: tipo de operación, **origen** (anti-phishing), **desafío** (un solo uso, 5 min, en caché), **hash del sitio** (rpId), banderas **UP** (presencia) y **UV** (huella/PIN obligatorio), **contador** (si retrocede, posible clon) y la **firma**.
- **Inicio de sesión:** botón **"Entrar con huella"** en el login (correo opcional: con correo ofrece sus llaves; sin correo, el dispositivo muestra las suyas). Mensaje de error genérico. Entrar con huella también abre la ventana de 30 minutos.
- **Cambios críticos (step-up):** filtro `Filters/RequireRecentVerificationAttribute.cs` + claim `stepup_at` en la cookie (`Services/StepUp.cs`). Protege: **todo el catálogo**, Configuración, Usuarios, crear asesor, activar/desactivar usuarios, exportar auditoría (Admin) y **Revisar documentos** (Asesor). Si no verificó en 30 min → `/Security/Verify` y vuelve a donde estaba. Barra superior: "🔓 Verificado · 24 min" o "🔒 Verificar para cambios".
- **Respaldo:** si el usuario **todavía no registró** ninguna huella, puede confirmar con su **contraseña** (se le recomienda registrar una). Si ya tiene huella, la contraseña **no** sirve para esto.
- **Seguridad (todos los roles):** página para registrar dispositivos con nombre, ver último uso y quitarlos. Todo queda en la auditoría.

#### Archivos creados/modificados
| Archivo | Acción | Para qué sirve |
|---|---|---|
| `Services/ExchangeRateService.cs`, `Views/Shared/_ExchangeRateNote.cshtml` | Creados | Tipo de cambio en tiempo real y su explicación en pantalla |
| `Controllers/BudgetController.cs`, `Views/Budget/Index.cshtml`, `Details.cshtml` | Modificados | Usan el servicio y muestran fuente/hora |
| `Controllers/AdminController.cs`, `Models/ViewModels/AdminViewModels.cs`, `Views/Admin/Settings.cshtml` | Modificados | Modo automático/manual, cotización en vivo; acciones críticas con 🔐 |
| `Models/User.cs` (`IsOnDuty`), `Services/Notifier.cs` | Modificados | Turnos y avisos a los asesores en turno |
| `Controllers/AdvisorController.cs`, `Views/Advisor/Index.cshtml`, `Models/ViewModels/RoleDashboardViewModels.cs` | Modificados | Entrar/salir de turno y equipo |
| `Controllers/ChatController.cs`, `Models/ViewModels/ChatViewModels.cs`, `Views/Chat/Conversation.cshtml`, `Inbox.cshtml` | Modificados | Grupo, avatares, último asesor, "Sin responder" |
| `Models/UserCredential.cs`, `Services/WebAuthnService.cs`, `Services/StepUp.cs`, `Filters/RequireRecentVerificationAttribute.cs` | Creados | Biometría y verificación de 30 minutos |
| `Controllers/SecurityController.cs`, `Views/Security/Index.cshtml`, `Verify.cshtml`, `wwwroot/js/webauthn.js` | Creados | Registrar huella, verificar identidad, JS de WebAuthn |
| `Controllers/AccessController.cs`, `Views/Access/Login.cshtml` | Modificados | Entrar con huella |
| Catálogo (5 controladores), `ReviewsController.cs` | Modificados | `[RequireRecentVerification]` |
| `Views/Shared/_Layout.cshtml`, `wwwroot/css/site.css` | Modificados | Insignia de verificación, enlace "Seguridad", estilos del grupo |
| `Data/AppDbContext.cs`, `Data/DbSeeder.cs`, `Program.cs` | Modificados | DbSet + índice único, 3 asesores demo, registro de servicios (`AddHttpClient`, `AddMemoryCache`, `WebAuthnService`) |
| `Migrations/…_AddOnDutyAndPasskeys.cs` | Generado | Columna `IsOnDuty`, tabla `UserCredentials` y la asesora demo en turno |

#### Comandos ejecutados
```powershell
curl https://criptoya.com/api/binancep2p/USDT/BOB/1          # comprobar la fuente del dólar paralelo
curl "https://api.frankfurter.dev/v1/latest?base=EUR&symbols=USD"   # comprobar EUR/USD
dotnet ef migrations add AddOnDutyAndPasskeys --configuration Release
dotnet ef database update ; dotnet run --launch-profile http   # en la terminal del usuario
dotnet run emu.cs -- http://localhost:5073                     # lector de huella SIMULADO (C#, archivo suelto de .NET 10)
bash test_fx_group.sh                                          # tipo de cambio + chat grupal
```

#### Decisiones y por qué
- **WebAuthn y no "leer la huella"**: ninguna web puede (ni debe) recibir la huella; el estándar hace que el dispositivo verifique y solo firme. Es lo más seguro y es lo que usan los bancos.
- **Sin paquete NuGet** (p. ej. Fido2): la regla del proyecto lo limita; con `getPublicKey()` + criptografía de .NET alcanza y se explica en una clase.
- **30 minutos en la cookie** (claim `stepup_at`): simple, sin tabla extra; al cerrar sesión se pierde (más seguro).
- **Respaldo con contraseña solo si no hay huella registrada**: así el sistema nunca deja al Admin bloqueado en una PC sin lector, pero quien ya registró su huella no puede saltársela.
- **Turnos y avisos:** el chat sigue siendo uno por estudiante (el "grupo"), lo que cambia es **a quién se avisa** y cómo se **muestra** el equipo.

#### Cómo comprobar que funciona
1. **Tipo de cambio:** como estudiante, calcular un presupuesto → bajo los totales "1 € ≈ Bs. 13,xx · ● En tiempo real". Como Admin → Configuración (pide verificación) → pasar a Manual con 13.50 → la calculadora muestra 13,50 "Valor de respaldo" → volver a Automático.
2. **Chat grupal:** como estudiante, Chat → ver los 3 asesores y quién está en turno → escribir. En incógnito, `asesor2@…` → aviso en la campanita → responder. `asesor3@…` (fuera de turno) no recibió aviso pero ve todo el historial.
3. **Huella:** en una PC con Windows Hello (o un celular): menú del usuario → **Seguridad** → **Registrar huella**. Cerrar sesión → **Entrar con huella**. Como Admin, ir a **Cursos** → si pasaron 30 min, pide la huella.

**Resultado real obtenido:**
| Prueba | Resultado |
|---|---|
| Lector simulado (C#): 30 casos — cambios bloqueados sin verificar, registro, reuso del desafío, login solo con huella, **ataques** (firma alterada, repetición, contador que retrocede, sin UV, otro origen, userHandle ajeno, desafío inventado), verificación de 30 min, contraseña inválida como respaldo si hay huella, respaldo con contraseña sin huella, estudiante sin verificación extra | **30 / 30 OK** |
| Tipo de cambio: calculadora en tiempo real (1 € ≈ 13,08), fuentes, modo manual exige valor, manual 13,50 → "Valor de respaldo", vuelta a automático, panel y Configuración | **Todo OK** |
| Chat grupal: grupo con 3 asesores, aviso solo a los 2 en turno (Mariela 0), "Sin responder", "Última respuesta: Carlos", contexto completo para Mariela, avatares, JSON con `senderId`/`initials`, entrar en turno → 3 en turno | **Todo OK** |
| Navegador: botón "Entrar con huella" en el login; chat grupal en celular (375 px) | ✔ |

> ⚠ La **huella real** depende del hardware: hay que probarla en una PC con Windows Hello o con un celular. El servidor quedó verificado con el lector simulado, que genera llaves y firmas exactamente como un dispositivo real.

#### Errores encontrados y cómo se resolvieron
- **El simulador en C# no podía convertir a JSON**: los archivos `.cs` sueltos de .NET 10 desactivan la serialización por reflexión. *Solución:* `#:property PublishAot=false` al inicio del archivo.
- **Código poco claro** al cargar mensajes (`ContinueWith`): se reescribió de forma directa (consulta → bucle para las iniciales).
- **Pruebas:** la primera opción del combo de cursos es "— Elige un curso —" (sin valor) y la casilla del transporte ocupa dos líneas en el HTML; se ajustaron los scripts (no eran errores de la app).

#### Pendientes / deuda técnica
- Probar la huella con el hardware real de la presentación.
- Asignar estudiantes a un asesor concreto (hoy todos ven todo el grupo).

---

### Sprint 7 — Pruebas funcionales
**Fechas (cronograma):** 5–6 dic (adelantado al 2-dic) · **Responsables:** Ambos

#### Objetivo
Comprobar **todo el sistema en su estado final** con una matriz de pruebas funcionales, corregir defectos y revisar el diseño en pantalla pequeña.

#### Cómo se probó
- Pruebas HTTP automáticas con `curl` (cookies + token antiforgery), contra la app real (`dotnet run --launch-profile http`, puerto 5073) y la BD LocalDB real.
- Lector de huella simulado en C# para la biometría (30 casos, ver bloque 5).
- Navegador integrado (Chromium) en tamaño escritorio y **celular (375 px)**.

#### Matriz de pruebas funcionales
| ID | Módulo | Caso | Pasos (resumen) | Esperado | Obtenido | Estado |
|---|---|---|---|---|---|---|
| T01 | Registro | Registro válido | Formulario con adulto, contraseña fuerte | Cuenta creada → Login | Redirige a Login | ✅ |
| T02 | Registro | Email repetido | Mismo correo otra vez | "Ya existe una cuenta" | Mensaje mostrado | ✅ |
| T03 | Registro | Contraseña débil | `abc` | Rechazado | "al menos 8… letra y número" | ✅ |
| T04 | Registro | Confirmación distinta | Clave1234 / Clave9999 | Rechazado | "no coinciden" | ✅ |
| T05 | Registro | Menor de 18 | Nacimiento hace 16 años | Rechazado | "mayor de 18" | ✅ |
| T06 | Login | Contraseña incorrecta | Credenciales malas | No entra, mensaje genérico | 200 + mensaje | ✅ |
| T07 | Login | Estudiante | Login correcto | → /Dashboard | /Dashboard | ✅ |
| T08 | Login | Asesor | Login correcto | → /Advisor | /Advisor | ✅ |
| T09 | Login | Admin | Login correcto | → /Admin | /Admin | ✅ |
| T10 | Seguridad | POST sin antiforgery | POST /Access/Login sin token | 400 | 400 | ✅ |
| T11 | Roles | Estudiante → /Admin | GET | Denegado | /Access/Denied | ✅ |
| T12 | Roles | Estudiante → /Reviews | GET | Denegado | /Access/Denied | ✅ |
| T13 | Roles | Asesor → /Courses | GET | Denegado | /Access/Denied | ✅ |
| T14 | Roles | Admin → /Chat/Inbox | GET | Denegado | /Access/Denied | ✅ |
| T15 | Roles | Visitante → /Dashboard | GET | Pide login | /Access/Login | ✅ |
| T16 | Perfil | Prefijo con banderas | Editar perfil | Lista de países | Presente | ✅ |
| T17 | Perfil | Menor de 18 | Nacimiento hace 16 años | Rechazado | "mayor de 18" | ✅ |
| T18 | Perfil | Semanas 60 | Guardar | Rechazado | "entre 1 y 52" | ✅ |
| T19 | Calculadora | Separación | Calcular | Dos bloques, sin total general | Pagos / Fondos separados | ✅ |
| T20 | Calculadora | 25 semanas | Curso 200 €/sem | Pagos € 12.980,00 | € 12,980.00 | ✅ |
| T21 | Calculadora | Fondos | Ídem | Fondos € 4.000,00 aparte | € 4,000.00 | ✅ |
| T22 | Calculadora | Mínimo (1 semana) | Calcular | € 2.180,00 | € 2,180.00 | ✅ |
| T23 | Calculadora | Máximo (52 semanas) | Calcular | € 25.130,00 | € 25,130.00 | ✅ |
| T24 | Calculadora | 53 semanas | Calcular | Rechazado | "entre 1 y 52" | ✅ |
| T25 | Calculadora | Costo por semana opcional | + transporte 30 €/sem | Pagos € 13.730,00 (fondos igual) | € 13,730.00 · fondos 4,000.00 | ✅ |
| T26 | Calculadora | Equivalente en Bs. | Ídem | Con fuente y estado | 1 € ≈ Bs. 13.08, "En tiempo real" | ✅ |
| T27 | Presupuestos | Guardar | Botón Guardar | Se guarda la "foto" | id creado | ✅ |
| T28 | Presupuestos | Listar | Mis presupuestos | Aparece | Aparece | ✅ |
| T29 | Privacidad | Presupuesto ajeno | Otro estudiante cambia el id | 404 | 404 | ✅ |
| T30 | CSV | Exportar presupuesto | Descargar | `text/csv` | `text/csv` | ✅ |
| T31 | Privacidad | CSV ajeno | Otro estudiante | 404 | 404 | ✅ |
| T32 | Checklist | Condición "rechazo previo" | Lucía vs demo | Solo Lucía | Solo Lucía | ✅ |
| T33 | Checklist | Condición "planea trabajar" | Lucía | Aparece | Aparece | ✅ |
| T34 | Checklist | Requisito de menores | Lucía | No aparece (desactivado) | No aparece | ✅ |
| T35 | Documentos | Archivo falso | `.pdf` que no es PDF | Rechazado | "no parece un PDF" | ✅ |
| T36 | Documentos | PDF válido | Subir | En revisión | En revisión | ✅ |
| T37 | Biometría | Asesor → revisar | GET /Reviews | Pide verificación | /Security/Verify | ✅ |
| T38 | Revisión | Rechazar sin mensaje | POST sin nota | No se permite | Sigue pendiente | ✅ |
| T39 | Revisión | Aprobar | POST | Cuenta en el progreso | "Aprobado por…" | ✅ |
| T40 | Avisos | Documento aprobado | Campanita del estudiante | Aviso | Aviso presente | ✅ |
| T41 | Chat | Mensaje al grupo | Estudiante escribe | Bandeja "Sin responder" | Presente | ✅ |
| T42 | Privacidad | Chat ajeno | Otro estudiante pide `Poll` ajeno | No lo ve | Solo el suyo | ✅ |
| T43 | Biometría | Admin → catálogo | GET /Courses | Pide verificación | /Security/Verify | ✅ |
| T44 | CRUD Admin | Crear curso | Formulario | Creado | Redirige a lista | ✅ |
| T45 | CRUD Admin | Validación | Nombre vacío, monto −5 | Mensajes en español | "obligatorio", "≥ 0" | ✅ |
| T46 | CRUD Admin | Borrar en uso | Curso usado en un presupuesto | Se desactiva | "DESACTIVÓ en lugar de borrarse" | ✅ |
| T47 | Auditoría | Registro | Ver auditoría | Catálogo, aprobaciones, fallidos | Presentes | ✅ |
| T48 | Auditoría | Privacidad | Buscar texto del chat / contraseña | No aparecen | No aparecen | ✅ |
| T49 | Auditoría | CSV | Exportar | `text/csv` | `text/csv` | ✅ |
| T50 | Configuración | Tipo de cambio | Abrir | Cotización en vivo | "Ahora en el mercado" | ✅ |
| T51 | Errores | Página inexistente | /no-existe | 404 amigable | 404 amigable | ✅ |
| B01–B30 | Biometría | Lector simulado | Ver bloque 5 | Todos | 30/30 | ✅ |
| G01–G10 | Tipo de cambio y chat grupal | Ver bloque 5 | | Todos | Todos OK | ✅ |
| R01 | Responsive | Chat y dashboard en 375 px | Navegador en modo celular | Legible, menú ☰ | Correcto | ✅ |
| R02 | Otro navegador | Firefox / Edge | **Prueba manual del equipo** | Igual que en Chrome | *(anotar)* | ⏳ |
| R03 | Huella real | Windows Hello o celular | **Prueba manual del equipo** | Registrar y entrar con huella | *(anotar)* | ⏳ |

**Total automático:** 51/51 (matriz) + 30/30 (biometría) + pruebas de tipo de cambio y chat grupal, todas correctas.

#### Errores encontrados y cómo se resolvieron
- En la regresión final **no apareció ningún defecto de la aplicación**. Dos casos fallaron en el primer intento por errores **del script de prueba** (T25: la casilla del transporte ocupa dos líneas en el HTML y no se leyó su id; T26 dependía de T25); se corrigió el script y pasaron.
- Defectos reales encontrados **durante el desarrollo** de los bloques (ya corregidos y anotados en cada bloque): página del chat corrida por `scrollIntoView` (bloque 3), auditoría del catálogo que no se guardaba (bloque 4), advertencia de nulos en el plan de viaje (bloque 2), archivo de 0 KB (bloque 2).

#### Pendientes
- **R02** y **R03** los prueba el equipo (otro navegador y huella con hardware real) y anota el resultado en esta tabla.
- Los datos creados por las pruebas siguen en la BD local: se eliminan al **recrear la base desde cero** (verificación final del Sprint 8, requiere confirmación del equipo).

---

### Sprint 8 — Correcciones, documentación y presentación
**Fechas (cronograma):** 7–8 dic (adelantado al 2-dic) · **Responsables:** Ambos

#### Qué se hizo
- **Limpieza de código:** sin `TODO`, código muerto ni mensajes de depuración; build con **0 errores y 0 advertencias**.
- **README.md** en la raíz: qué es, funcionalidades por rol, tecnología, requisitos, cómo ejecutar (4 comandos), usuarios demo, estructura de carpetas y fuentes del tipo de cambio.
- **docs/GUION_PRESENTACION.md:** preparación previa, guion de demo de ~10 minutos (pantalla, quién, qué hacer, qué decir), 11 preguntas probables con respuesta corta y reparto Stif/Franz según el cronograma.
- **Bitácora completa:** secciones 1–4 al día (roles, 22 RF, modelo con `UserCredential` e `IsOnDuty`, diagrama ER, rutas con 🔐), bloque 5, Sprint 7 (matriz), Sprint 8, glosario ampliado, anexo de usuarios y **anexo D de limitaciones y trabajo futuro**.
- **EXPLICACION_PARA_CLASE.md:** secciones nuevas en lenguaje simple.
- **.docx:** no se generó porque **pandoc no está instalado** (`winget install --id JohnMacFarlane.Pandoc` y luego `pandoc docs/BITACORA_DESARROLLO.md -o docs/BITACORA_DESARROLLO.docx`).

#### Verificación final desde cero
La verificación pide **borrar la base local y recrearla** (`dotnet ef database drop` → `dotnet ef database update` → `dotnet run`) para confirmar que el proyecto arranca solo con el README y el seeder. Borrar la base es irreversible para los datos locales, así que quedó pendiente. **Actualización 3-dic:** quedó cubierta con la migración a Supabase: la base se creó **vacía** en la nube con `dotnet ef database update` y el seeder cargó todo al arrancar (ver "Migración a la nube").

---

### Migración a la nube — PostgreSQL en Supabase + Supabase Storage
**Fecha:** 3-dic-2026 · **Pedido del equipo:** "que la base de datos esté en la nube (Firebase) y guardar los PDF sin pagar ni poner tarjeta".

#### Objetivo
Que la base de datos y los documentos dejen de depender de la PC (LocalDB y `App_Data/uploads`) y vivan en la nube, gratis y sin tarjeta, sin cambiar el funcionamiento del sistema.

#### Decisión: Supabase en vez de Firebase
| Opción | Base de datos | Archivos | Problema |
|---|---|---|---|
| Firebase | Firestore (NoSQL, documentos) | Storage | Storage exige el plan **Blaze (tarjeta)**; Firestore no es relacional: habría que reescribir EF Core, las FK, los `Include` y los reportes `group by` |
| **Supabase (elegido)** | **PostgreSQL** (relacional) | Storage 1 GB gratis | Ninguno para el proyecto: plan gratis sin tarjeta, y EF Core funciona igual cambiando solo el proveedor |

#### Qué se hizo
- **Proveedor de EF Core:** `Microsoft.EntityFrameworkCore.SqlServer` → **`Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4** (el 11.x no es compatible con net10). Se quitó `System.Security.Cryptography.Pkcs` (solo hacía falta por SqlClient). `Program.cs`: `UseNpgsql(...)` y el interruptor `Npgsql.EnableLegacyTimestampBehavior` (el proyecto usa `DateTime.Now`; así se guardan como `timestamp` sin zona, igual que antes).
- **Migraciones regeneradas:** las de SQL Server no sirven en PostgreSQL (tipos `nvarchar`, `IDENTITY`, etc.). Se borraron y se creó **una sola**: `InitialCreatePostgres` (18 tablas). Al final agrega un bloque `REVOKE` que quita todo permiso a los roles `anon` y `authenticated` de Supabase: así **nadie** puede leer las tablas con la API pública de Supabase; solo nuestra app, que entra con el usuario de la base.
- **Búsqueda sin distinguir mayúsculas:** PostgreSQL compara con mayúsculas, SQL Server no. La búsqueda de la auditoría usa `EF.Functions.ILike`.
- **Documentos en Supabase Storage:** `Services/DocumentStorage.cs` ahora sube, lee y borra con la API REST de Storage usando `HttpClient` (sin paquetes extra), en el bucket **privado** `documentos`, ruta `{UserId}/{guid}.pdf`. Las mismas reglas: PDF/JPG/PNG ≤ 5 MB, firma de bytes y nombre aleatorio. Los archivos solo se ven a través de nuestros controladores (dueño o asesor). Si no hay llaves configuradas, sigue guardando en `App_Data/uploads` (respaldo).
- **Secretos fuera del repositorio:** el repo es público, así que `appsettings.json` tiene los valores vacíos. La cadena de conexión y la llave secreta se guardan con **`dotnet user-secrets`** (`UserSecretsId` en el `.csproj`), en el perfil de Windows de cada integrante. Si falta la cadena, la app muestra un mensaje en español con el comando a ejecutar.
- **Proyecto Supabase:** `ruta-europa` (ref `gwnpkataqskvlyqyzwrj`, región us-west-2), conexión por **Session pooler** (puerto 5432, compatible con IPv4).

#### Archivos
| Archivo | Cambio |
|---|---|
| `RutaEuropa.csproj` | Npgsql 10.0.4 en lugar de SqlServer + Pkcs; `UserSecretsId` |
| `Program.cs` | `UseNpgsql`, interruptor de fechas, mensaje si falta la cadena, `AddHttpClient<DocumentStorage>` |
| `appsettings.json` | Cadena vacía + sección `Supabase` (Url, ServiceRoleKey vacíos; Bucket `documentos`) |
| `Services/DocumentStorage.cs` | Reescrito: Supabase Storage o disco; métodos `async` |
| `Controllers/ChecklistController.cs`, `ReviewsController.cs` | Leen y borran archivos con `await` |
| `Controllers/AdminController.cs` | `ILike` en la búsqueda de auditoría |
| `Migrations/20261203040441_InitialCreatePostgres.cs` | Única migración (18 tablas + `REVOKE` a `anon`/`authenticated`) |

#### Comandos
```powershell
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.0.4
dotnet ef migrations add InitialCreatePostgres --configuration Release
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=aws-1-us-west-2.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.<ref>;Password=<...>;SSL Mode=Require"
dotnet user-secrets set "Supabase:Url" "https://<ref>.supabase.co"
dotnet user-secrets set "Supabase:ServiceRoleKey" "<secret key>"
dotnet ef database update --configuration Release     # creó las 18 tablas en Supabase
dotnet run --launch-profile http --configuration Release   # el seeder cargó roles, usuarios demo y catálogo
```

#### Cómo comprobarlo
1. `dotnet run --launch-profile http` → http://localhost:5073 → entrar con los usuarios demo.
2. Supabase → **Table Editor**: se ven las tablas (`Users`, `Courses`, …) con los datos del seeder.
3. Como estudiante, subir un PDF en "Plan de viaje y documentos" → Supabase → **Storage → documentos → {UserId}/**: aparece el archivo. Abrirlo desde la app funciona; el bucket es privado (no hay enlace público).

#### Resultados de la verificación
- Build: **0 errores, 0 advertencias**. `database update`: OK. La app arranca y la portada responde 200.
- Consultas directas a Supabase: 19 tablas (18 + `__EFMigrationsHistory`); `anon`/`authenticated` con **0 permisos** sobre las tablas; bucket `documentos` **privado**; el PDF de la prueba está en Storage y su registro en `UserRequirementProgress`.
- Suite del Sprint 7 contra Supabase: **49/51 en la primera corrida**. Las 2 fallas (T25, T26) eran un error del **script**: la expresión `[0-9]*$` no capturaba el id del costo porque la línea termina en comillas, y se enviaba un valor vacío. Se corrigió (`grep -oE '[0-9]+'`). Repetido a mano con el curso 1 y transporte: **€ 13,730.00** y "En tiempo real" ✔. Las corridas siguientes fallan en casos que suponen una base recién creada (Lucía ya con documentos aprobados, cursos de prueba creados), no por la migración.

#### Errores
- `Npgsql.EntityFrameworkCore.PostgreSQL` 11.0.0 no instala en net10 → se fijó 10.0.4.
- 97 errores de compilación por las migraciones viejas de SQL Server → se eliminaron.
- `dotnet ef migrations add` necesita una cadena aunque no se conecte → se pasó una ficticia por variable de entorno solo para generar.
- El interruptor "Automatically expose new tables" de la Data API de Supabase no quedaba guardado → se resolvió con el `REVOKE` dentro de la migración (más seguro: queda en el código).

#### Pendientes
- La base de Supabase tiene algunos usuarios y cursos creados por las pruebas automáticas (correos `s7…@rutaeuropa.test`). Se pueden dejar o limpiar antes de la presentación (requiere confirmación).
- Cada integrante debe configurar sus `user-secrets` una vez (README).

---


### Mejora — Inicio de sesión en dos pasos con huella o contraseña (estilo Teams)
**Fecha:** 3-dic-2026 · **Pedido del equipo:** "como en Teams: pones tu correo y luego puedes poner tu huella (escaneando un QR con el teléfono) o, si no quieres, tu contraseña".

#### Qué se hizo
- **Paso 1:** el login pide solo el **correo** → *Siguiente* (`POST /Access/LoginEmail`).
- **Paso 2:** si esa cuenta tiene huella registrada, se abre sola la ventana de la huella (**"Usar mi huella"**) y debajo está **"Usar mi contraseña en su lugar"**. Si no tiene huella, pide la contraseña directamente. Un correo **inexistente se ve igual** que una cuenta sin huella: no se revela quién está registrado. Si la contraseña es incorrecta, se queda en el paso 2 con el correo escrito y el enlace *Cambiar*.
- **Huella con el celular (QR):** en *Seguridad* hay dos botones: **"💻 En esta computadora"** (`authenticatorAttachment: platform`, Windows Hello) y **"📱 Con mi celular (QR)"** (`cross-platform` + `hints: ["hybrid"]`): el navegador muestra un QR, se escanea con la cámara del celular y se pone la huella en el celular. La llave queda guardada en el administrador de contraseñas de **Google** (Android) o en el llavero de **Apple** (iPhone), así que la próxima vez se entra igual: correo → QR → huella. Es el mismo estándar (WebAuthn, transporte *hybrid*) que usan Microsoft/Teams y Google; no hizo falta código nuevo de criptografía.
- **Invitación:** quien entra con contraseña y aún no tiene huella ve una vez el aviso *"¿Quieres entrar más rápido? Activar huella / Ahora no"* (`TempData["OfferPasskey"]`).
- Se mantiene el enlace pequeño *"Entrar con una llave de acceso sin escribir el correo"*.

#### Archivos
| Archivo | Cambio |
|---|---|
| `Controllers/AccessController.cs` | Acción `LoginEmail` (paso 1); el POST de `Login` vuelve al paso 2 si hay error; invitación tras entrar |
| `Models/ViewModels/LoginViewModel.cs` | `Step` y `HasPasskey` (con `[BindNever]`: los decide el servidor) |
| `Views/Access/Login.cshtml` | Reescrita en dos pasos; cambio huella ↔ contraseña sin recargar |
| `Controllers/SecurityController.cs` | `RegisterOptions(mode)`: `device` o `phone` |
| `Views/Security/Index.cshtml`, `wwwroot/js/webauthn.js` | Dos botones de registro; `hints`; mensaje si la PC no tiene lector |
| `Views/Shared/_Alerts.cshtml` | Aviso "Activar huella / Ahora no" |

#### Cómo comprobarlo
1. `/Access/Login` → escribir `estudiante@rutaeuropa.test` → *Siguiente* → pide contraseña (aún sin huella) → entrar → aparece *"Activar huella"*.
2. *Seguridad* → **📱 Con mi celular (QR)** → escanear el QR con el celular → poner la huella.
3. Cerrar sesión → correo → *Siguiente* → se abre la ventana de la huella → elegir el celular/QR → huella → entra. *"Usar mi contraseña en su lugar"* sigue funcionando.

#### Resultados
- Build 0/0. Lector simulado (`emu.cs`): **40/40**. A los 30 casos anteriores se suman 10 nuevos: paso 2 sin y con huella, correo inexistente igual que sin huella, correo inválido, opciones *platform* vs *cross-platform + hybrid*, contraseña mala se queda en el paso 2, invitación una sola vez y **limpieza de las huellas de prueba** (la base de Supabase es compartida).
- Probado en el puerto 5080 porque Visual Studio tenía la app abierta en el 5073.
- **Pendiente manual:** probar el QR con un celular real (necesita Bluetooth encendido en la PC y en el celular).

#### Error encontrado en la prueba del equipo: "el QR se queda colgado"
- **Síntoma:** al escanear el QR, el celular se quedaba "conectando" y nunca terminaba. No llegaba nada al servidor: no había huellas guardadas ni intentos rechazados en la auditoría.
- **Causa:** la PC de desarrollo es de escritorio y **no tiene Bluetooth** (`Get-PnpDevice -Class Bluetooth` → 0 dispositivos). El estándar exige Bluetooth para el QR (transporte *hybrid*), así comprueba que el celular está cerca y evita el phishing a distancia. El navegador lo confirma con `PublicKeyCredential.getClientCapabilities()`: `hybridTransport: false`. Tampoco hay Windows Hello configurado (`isUserVerifyingPlatformAuthenticatorAvailable()` → `false`).
- **Solución en la app:**
  - *Seguridad* detecta las dos cosas. Desactiva el botón que no puede funcionar y explica qué hacer: configurar un PIN de Windows Hello, conectar un adaptador Bluetooth USB o abrir la app en el celular.
  - El login cambia el consejo del QR cuando no hay Bluetooth.
  - El tiempo de espera pasa de 60 s a 180 s (escanear un QR toma más).
  - El botón ahora se llama "En este dispositivo", porque en el celular es su propia huella.
- **Usar la huella del celular sin Bluetooth:** abrir Ruta Europa **en el navegador del celular** mediante un túnel https (Dev Tunnels de Visual Studio). Se agregó `UseForwardedHeaders` (solo en *Development*) para que la app reconozca la dirección https del túnel; si no, la huella rechaza el origen. Comprobado simulando las cabeceras del túnel: `rpId` = dominio del túnel; sin túnel = `localhost`. `emu.cs` sigue 40/40.
- **Nota:** cada huella queda ligada a la dirección (dominio) en que se registró. Una huella registrada en el túnel sirve en esa misma dirección; por eso conviene un túnel **persistente** (misma URL siempre).


---

## Anexos

### A. Usuarios de prueba (SOLO DESARROLLO)
> ⚠ **SOLO DESARROLLO.** Estas contraseñas son públicas y solo existen para probar localmente. Se guardan **hasheadas** en la BD.

| Rol | Email | Contraseña |
|---|---|---|
| Admin | `admin@rutaeuropa.test` | `Admin123!` |
| Student | `estudiante@rutaeuropa.test` | `Estudiante123!` |
| Student (Lucía) | `estudiante2@rutaeuropa.test` | `Estudiante123!` |
| Advisor (asesora, en turno) | `asesor@rutaeuropa.test` | `Asesor123!` |
| Advisor (asesor, en turno) | `asesor2@rutaeuropa.test` | `Asesor123!` |
| Advisor (asesora, fuera de turno) | `asesor3@rutaeuropa.test` | `Asesor123!` |

- **Estudiante Demo**: perfil parcial (Cochabamba, estudiante universitario, 25 semanas), ideal para mostrar cómo se completa el perfil. Tiene una consulta de ejemplo al asesor.
- **Lucía Demo**: 22 años (antes 16; cambió con la regla "solo mayores de 18"), con rechazo de visa previo y **planea trabajar con 12 semanas**: muestra el requisito condicional por rechazo y el **aviso de semanas mínimas**.
- **Asesora Demo**: rol Asesor. Responde el chat de ejemplo del estudiante demo, revisa documentos y solicitudes. Los demás asesores los crea el Admin en "Usuarios y asesores".

### B. Glosario
| Término | Significado simple |
|---|---|
| **MVC** | Modelo–Vista–Controlador: separa datos, pantallas y lógica que las une. |
| **Razor** | Sintaxis que mezcla HTML con C# en archivos `.cshtml`. |
| **ORM / EF Core** | Herramienta que convierte clases C# en tablas y LINQ en SQL. |
| **Code First** | Se escriben primero las clases; la BD se genera a partir de ellas. |
| **Migración** | Archivo que describe un cambio en la estructura de la BD; se aplica con `database update`. |
| **Hash** | Transformación irreversible de un texto; se usa para guardar contraseñas de forma segura. |
| **Cookie de autenticación** | Archivo pequeño y cifrado que el navegador envía en cada petición para indicar quién es el usuario. |
| **ViewModel** | Clase diseñada solo para una pantalla/formulario, con los campos exactos que se necesitan. |
| **Sobre-posting** | Ataque en el que se envían campos extra en un formulario para modificar datos no permitidos. |
| **Antiforgery (CSRF)** | Token oculto en formularios que evita que otro sitio envíe peticiones en nombre del usuario. |
| **NuGet** | Gestor de paquetes (librerías) de .NET. |
| **Dependencia transitiva** | Paquete que no instalamos directamente, pero que llega porque otro paquete lo necesita. |

| **Entidad** | Clase C# que representa una tabla de la BD (p. ej. `Course` → tabla `Courses`). |
| **DbContext / DbSet** | El DbContext es la "conexión inteligente" con la BD; cada DbSet es una tabla que se puede consultar con LINQ. |
| **PK (clave primaria)** | Columna que identifica de forma única cada fila (p. ej. `CourseId`). |
| **FK (clave foránea)** | Columna que apunta a la PK de otra tabla y crea la relación (p. ej. `User.RolId` → `Rols.RolId`). La BD impide valores que no existan. |
| **Clave compuesta** | PK formada por dos columnas juntas (`UserId` + `RequirementId`). |
| **Propiedad de navegación** | Propiedad que permite pasar de un objeto a su relacionado (`user.Rol.RolName`). |
| **Data Annotations** | Atributos como `[Required]` o `[Range]` sobre las propiedades; validan formularios y definen columnas. |
| **Fluent API** | Configuración del modelo escrita en código dentro de `OnModelCreating`. |
| **Cascade / Restrict / SetNull** | Qué pasa con los "hijos" al borrar el "padre": se borran / se impide el borrado / la FK queda vacía. |
| **Seeder** | Código que inserta datos iniciales. **Idempotente** = ejecutarlo varias veces da el mismo resultado que una. |
| **Enum** | Lista cerrada de valores con nombre, guardada como número en la BD. |

| **Autenticación** | Comprobar quién es el usuario (login). |
| **Autorización** | Decidir qué puede hacer el usuario ya identificado (`[Authorize]`, roles). |
| **Claim** | Dato del usuario guardado en la cookie cifrada (UserId, nombre, email, rol). |
| **`[Authorize]`** | Atributo que exige sesión iniciada; con `Roles="Admin"` exige además ese rol. |
| **TempData** | Mensaje que sobrevive a una redirección (p. ej. "¡Cuenta creada!"). |
| **Layout** | Plantilla común (menú + pie) que envuelve todas las páginas. |

| **Servicio (`Services/`)** | Clase con lógica de negocio (cálculos) separada del controlador y de las vistas. |
| **`IValidatableObject`** | Interfaz que permite validaciones que dependen de varios campos o de la fecha de hoy. |
| **Partial view** | Trozo de vista reutilizable (`_VerificationBadge`), insertado con `<partial name="..." />`. |
| **Snapshot (foto)** | Copia de los datos en un momento dado, que no cambia aunque cambien los datos originales. |
| **BOM UTF-8** | Bytes al inicio de un archivo que le indican a Excel que el texto es UTF-8 (tildes y €). |
| **CRUD** | Create, Read, Update, Delete: crear, ver, editar y eliminar registros. |
| **`[Bind]` / lista blanca** | Indica qué campos del formulario se aceptan; el resto se ignora (contra el sobre-posting). |
| **Desactivar (borrado lógico)** | Marcar `IsActive = false` en lugar de borrar la fila: el dato deja de usarse, pero se conserva. |
| **Cultura** | Reglas de idioma y formato (fechas, separador decimal) con las que la app lee y muestra datos. |
| **Model binding** | El paso en el que ASP.NET convierte los textos del formulario en propiedades C#. |
| **Motor de reglas** | Código que decide algo a partir de datos (aquí: qué requisitos aplican según el perfil). |
| **Offcanvas** | Panel de Bootstrap que se desliza desde un costado; se usa para el menú en celular. |
| **SVG** | Formato de dibujo con vectores (líneas y formas) que se escribe como texto y se ve nítido en cualquier tamaño. |
| **Partial view** reutilizable | Ej.: `_Icon`, `_ProgressRing`: piezas de vista que se insertan en varias páginas. |
| **Código de estado HTTP** | Número con el que el servidor responde: 200 bien, 400 petición inválida, 403 sin permiso, 404 no existe, 500 error del servidor. |
| **Filtro global** | Regla que ASP.NET aplica a todas las acciones (p. ej. exigir el token antiforgery en todo POST). |
| **Revocar una sesión** | Invalidar la cookie de alguien antes de que expire (p. ej. al desactivar su cuenta). |

| **Rol Advisor (asesor)** | Rol que atiende a los estudiantes: chat, revisión de documentos y solicitudes. |
| **Auditoría** | Registro de quién hizo qué y cuándo (`AuditLogs`); lo consulta el Admin. |
| **Sondeo (polling)** | La página pregunta al servidor cada pocos segundos si hay algo nuevo (así funciona el chat). |
| **JSON** | Formato de texto para enviar datos entre el servidor y JavaScript. |
| **ViewComponent** | "Mini vista con su propio código" que se pone en el layout (la campanita de avisos). |
| **Firma del archivo (magic bytes)** | Primeros bytes que revelan el tipo real de un archivo (un PDF empieza por `%PDF`). |
| **multipart/form-data** | Tipo de formulario necesario para enviar archivos. |
| **XSS** | Ataque que mete código en un texto para que se ejecute en la pantalla de otro; se evita mostrando todo como texto. |
| **Principio de mínimo privilegio** | Cada usuario accede solo a lo que necesita para su trabajo. |
| **WebAuthn / passkey** | Estándar para entrar con huella, rostro o PIN del dispositivo: el dispositivo firma un desafío con una llave privada que nunca sale de él. |
| **Llave pública / privada** | Par de llaves: lo que firma la privada solo lo puede comprobar la pública. El servidor guarda solo la pública. |
| **Desafío (challenge)** | Número aleatorio de un solo uso que el dispositivo debe firmar; evita que se reutilice una firma vieja. |
| **Verificación escalonada (step-up)** | Pedir una verificación extra (la huella) antes de acciones críticas, válida por un tiempo (30 minutos). |
| **Filtro de acción** | Código que ASP.NET ejecuta antes de una acción; se usa como atributo, p. ej. `[RequireRecentVerification]`. |
| **Dólar paralelo** | Tipo de cambio real del mercado (≈ 12 Bs/USD), distinto del oficial (≈ 6,96). |
| **Caché** | Guardar un resultado un rato para no volver a calcularlo o pedirlo (el tipo de cambio se guarda 10 minutos). |

### C. Cómo correr el proyecto desde cero
1. Requisitos: .NET SDK 10, herramienta `dotnet-ef` (`dotnet tool install --global dotnet-ef --version 10.0.*`), internet y acceso al proyecto `ruta-europa` de Supabase.
2. `git clone https://github.com/Stif-creator/RutaEuropa.git` → `cd RutaEuropa\RutaEuropa`.
3. Guardar los 3 secretos con `dotnet user-secrets set` (cadena del Session pooler, `Supabase:Url`, `Supabase:ServiceRoleKey`); ver README.
4. `dotnet ef database update` → solo si la base de Supabase está vacía (crea las 18 tablas).
5. `dotnet run --launch-profile http` → abrir `http://localhost:5073`.
6. Entrar con las cuentas del Anexo A.

### D. Limitaciones conocidas y trabajo futuro
- **Alcance:** solo Bolivia → Irlanda y cursos de inglés. *Futuro:* otros países y tipos de viaje (el modelo ya separa catálogo, requisitos y fuentes).
- **Datos de ejemplo:** montos y requisitos sembrados están "SIN VERIFICAR"; el equipo debe cargar los reales con su fuente y fecha antes de usarlo con estudiantes.
- **Tipo de cambio:** depende de APIs públicas gratuitas (CriptoYa, Binance P2P, Frankfurter); si cambian o caen, se usa el respaldo manual. Es una referencia del mercado, no una cotización oficial.
- **Chat:** se actualiza por sondeo cada 5 s (no WebSockets); todos los asesores ven todas las conversaciones. *Futuro:* SignalR y asignar estudiantes a asesores.
- **Notificaciones:** solo dentro de la app. *Futuro:* correo / WhatsApp.
- **Biometría:** la verificación del dispositivo usa `attestation: "none"` (no se valida el fabricante del lector), como hacen la mayoría de sitios con passkeys. Necesita https o `localhost` y un dispositivo con huella, rostro, Windows Hello o un celular por QR. La ventana de 30 minutos vive en la cookie (cerrar sesión la termina).
- **Archivos:** en Supabase Storage (bucket privado, 1 GB gratis). *Futuro:* antivirus para los archivos subidos.
- **Nube gratuita:** el plan gratis de Supabase pausa el proyecto tras 7 días sin uso (se reactiva desde el panel) y no incluye copias de seguridad descargables.
- **Tabla `UserDocuments`:** en desuso desde el bloque 2; se puede eliminar en una migración futura.
- **App móvil:** no hay; la web es responsive.
