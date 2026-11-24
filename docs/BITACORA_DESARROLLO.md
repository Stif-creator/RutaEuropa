# Ruta Europa — Bitácora de desarrollo

**Sistema web de planificación y acompañamiento para estudiantes bolivianos que desean estudiar inglés en Irlanda**

| | |
|---|---|
| **Equipo** | Stif Lazo Barreto · Franz Villaroel Jattaco |
| **Carrera** | Ingeniería de Sistemas (2º año) |
| **Tecnología** | ASP.NET Core MVC (net10.0) + Razor + Entity Framework Core + SQL Server LocalDB |
| **Entrega final** | 8 de diciembre de 2026 |
| **Estado** | Sprint 2 terminado |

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
| **Visitante** | Persona sin sesión | Ver la página de inicio, registrarse, iniciar sesión, leer el aviso legal |
| **Student** | Usuario registrado (el registro público siempre crea Student) | Perfil, calculadora, presupuestos guardados, checklist, documentos, contactar asesor |
| **Admin** | Personal de la agencia (el primero se crea por el seeder) | Todo lo anterior + panel administrativo: cursos, servicios, costos, requisitos, fuentes oficiales, tipo de cambio, usuarios, solicitudes al asesor |

### 1.4 Requisitos funcionales (RF)

| ID | Requisito | Rol |
|---|---|---|
| RF-01 | Registro de usuario con nombre, email (único) y contraseña con confirmación. Crea un usuario con rol Student y un perfil vacío. | Visitante |
| RF-02 | Inicio y cierre de sesión. Mensaje genérico ante credenciales inválidas. | Visitante / todos |
| RF-03 | Ver y editar el perfil del estudiante (teléfono, fecha de nacimiento, ciudad, ocupación, fecha deseada de inicio, semanas de curso, curso preferido, rechazo de visa previo, si planea trabajar). | Student |
| RF-04 | Dashboard con % de perfil completo, % de checklist, último presupuesto y accesos rápidos. | Student |
| RF-05 | Calculadora de presupuesto: elegir curso, semanas, servicios de la agencia y costos opcionales. Muestra **dos bloques separados**: "Lo que pagarás" (Pagos) y "Lo que debes tener disponible/demostrar" (Fondos). **Nunca se suman en un solo total.** | Student |
| RF-06 | Guardar presupuestos como "foto" del cálculo, listarlos ("Mis presupuestos"), ver detalle y exportar a CSV. Un usuario solo ve sus presupuestos. | Student |
| RF-07 | Checklist de requisitos personalizado según el perfil, en dos pestañas: **Antes del viaje** y **Después de llegar a Irlanda**. Se marcan como completados y el progreso persiste. | Student |
| RF-08 | Gestión de documentos personales (solo metadatos: nombre, estado Pendiente/En proceso/Listo, notas, requisito vinculado). Generar documentos sugeridos desde el checklist. | Student |
| RF-09 | Panel administrativo: CRUD de cursos, servicios de la agencia, costos, requisitos y fuentes oficiales, indicando **fuente oficial y fecha de verificación**. | Admin |
| RF-10 | Los registros de catálogo en uso no se borran: se desactivan (`IsActive = false`). | Admin |
| RF-11 | Edición del tipo de cambio EUR→BOB (AppSetting) y listado de usuarios con opción de desactivar. | Admin |
| RF-12 | Contacto con un asesor: formulario de solicitud (precargado con nombre/email) y listado en el panel Admin con "Marcar atendida". | Student / Admin |
| RF-13 | Aviso legal visible en el pie de todas las páginas y destacado en calculadora y checklist. | Todos |
| RF-14 | Cada costo y requisito muestra una insignia "⚠ Sin verificar" o "✔ Verificado el dd/MM/yyyy · Fuente: X". | Todos |

### 1.5 Requisitos no funcionales (RNF)

| ID | Requisito |
|---|---|
| RNF-01 | **Seguridad:** contraseñas almacenadas con hash (`PasswordHasher<User>`), nunca en texto plano. |
| RNF-02 | **Seguridad:** todos los formularios POST protegidos con token antifalsificación (`[ValidateAntiForgeryToken]`). |
| RNF-03 | **Autorización:** controladores de datos con `[Authorize]`; panel admin con `[Authorize(Roles="Admin")]`. Ningún usuario accede a datos de otro cambiando un id en la URL. |
| RNF-04 | **Integridad:** base de datos relacional con claves foráneas, email único y montos `decimal(18,2)`. |
| RNF-05 | **Usabilidad:** interfaz en español, responsive básico (Bootstrap), mensajes de validación claros. |
| RNF-06 | **Mantenibilidad:** arquitectura MVC simple, como la vista en clase; código en inglés y comentado donde haga falta. |
| RNF-07 | **Veracidad:** los datos de ejemplo se marcan "EJEMPLO – SIN VERIFICAR"; los datos reales los carga el Admin con su fuente y fecha. |
| RNF-08 | **Portabilidad:** el proyecto se levanta desde cero con `dotnet ef database update` + `dotnet run` (seed automático). |

### 1.6 Casos de uso principales

| CU | Actor | Descripción breve |
|---|---|---|
| CU-01 Registrarse | Visitante | Completa el formulario → se crea su cuenta Student → puede iniciar sesión. |
| CU-02 Iniciar sesión | Visitante | Ingresa email y contraseña → entra al dashboard (o al panel Admin si es Admin). |
| CU-03 Completar perfil | Student | Llena sus datos → el sistema personaliza requisitos y semanas por defecto. |
| CU-04 Calcular presupuesto | Student | Elige curso, semanas y servicios → ve Pagos y Fondos por separado → puede guardarlo y exportarlo. |
| CU-05 Seguir checklist | Student | Revisa requisitos antes/después del viaje → marca los completados → ve su progreso. |
| CU-06 Gestionar documentos | Student | Registra el estado de cada documento que va preparando. |
| CU-07 Contactar asesor | Student | Envía una consulta → el Admin la ve y la marca como atendida. |
| CU-08 Mantener catálogo | Admin | Crea/edita/desactiva cursos, servicios, costos, requisitos y fuentes; marca la fecha de verificación. |

### 1.7 Fuera de alcance
- Otros países de destino (solo Irlanda) y otras nacionalidades (solo bolivianos).
- Otros tipos de viaje (trabajo, turismo, universidad): solo estudios de inglés.
- Pagos en línea (la calculadora solo estima; no cobra).
- Realización de trámites reales ante autoridades (solicitud de visa, registro migratorio, etc.).
- Subida de archivos reales (los documentos guardan solo información/metadatos), salvo que el equipo decida lo contrario más adelante.
- Notificaciones por correo, chat en tiempo real, app móvil.
- Garantía de resultados migratorios o asesoría legal.

---

## Sección 2 – Decisiones técnicas

### 2.1 ASP.NET Core MVC con vistas Razor
- **Qué es MVC:** patrón que separa la aplicación en **Modelo** (datos y reglas), **Vista** (lo que ve el usuario, archivos `.cshtml`) y **Controlador** (recibe la petición, usa el modelo y elige la vista).
- **Por qué:** es exactamente la arquitectura del proyecto de clase (`referencia/appMvcEf/`), así el equipo puede explicar cada parte.
- **Nota sobre Razor Pages:** el miniperfil del proyecto dice "ASP.NET Core Razor Pages". Se decidió usar **MVC con el motor Razor** (vistas `.cshtml`), que es lo que se vio en clase. Si el docente exige Razor Pages puro, se adaptará.

### 2.2 Base de datos relacional (SQL Server LocalDB) con EF Core Code First
- **Relacional:** los datos están muy conectados (usuario → perfil → progreso → documentos; curso/costo/requisito → fuente oficial). Necesitamos **integridad referencial** (claves foráneas) y consultas agregadas (sumas del presupuesto).
- **LocalDB:** versión ligera de SQL Server que viene con Visual Studio; ideal para desarrollo.
- **Entity Framework Core (EF Core):** es un **ORM**, traduce clases C# a tablas y consultas LINQ a SQL.
- **Code First:** primero escribimos las clases (modelos) y EF genera la base con **migraciones** (archivos que describen cada cambio de la BD, como un "historial de versiones"). No se crean tablas a mano con SQL.

### 2.3 Autenticación por cookies con roles propios y contraseñas con hash
- **Cookies:** al iniciar sesión el servidor entrega una cookie cifrada que identifica al usuario en cada petición. Es lo visto en clase y no requiere ASP.NET Identity (más complejo).
- **Roles propios:** tablas `Users` y `Rols` como en la referencia; roles `Admin` y `Student`.
- **Hash:** un hash es una transformación de un solo sentido; se guarda el hash de la contraseña, nunca la contraseña. Usamos `PasswordHasher<User>` (incluido en el framework), que además agrega "sal" aleatoria. Si alguien roba la BD, no obtiene las contraseñas.
- **Mejoras sobre la referencia:** hash en vez de texto plano, `[ValidateAntiForgeryToken]` en todos los POST, claim `NameIdentifier` con el UserId real (la referencia usaba `Name = "User"` fijo) y `[Authorize]` en los controladores.

### 2.4 Paquetes y herramientas
| Elemento | Versión | Para qué |
|---|---|---|
| .NET SDK | 10.0.400 | Compilar y ejecutar |
| Microsoft.EntityFrameworkCore.SqlServer | 10.0.12 | Proveedor de EF Core para SQL Server |
| Microsoft.EntityFrameworkCore.Tools | 10.0.12 | Soporte de migraciones |
| System.Security.Cryptography.Pkcs | 9.0.21 | **Excepción aprobada** a la lista de NuGet (ver 2.4.1) |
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
| `DocumentStatus` | Pending = 0 · InProgress = 1 · Ready = 2 |
| `AdvisorRequestStatus` | New = 0 · Attended = 1 |

### 3.2 Entidades (tablas)

| Entidad (tabla) | Campos clave | Relaciones | Al borrar el "padre" |
|---|---|---|---|
| `Rol` (Rols) | RolId, RolName (único) | 1–N con User | Restrict |
| `User` (Users) | UserId, FullName, Email (único), PasswordHash, RolId, CreatedAt, IsActive | N–1 Rol · 1–1 StudentProfile | — |
| `StudentProfile` | **UserId (PK = FK)**, Phone, BirthDate, CityOfResidence, Occupation, DesiredStartDate, CourseWeeks, PreferredCourseId?, HasPreviousVisaRefusal, PlansToWork, Notes | 1–1 User · N–1 Course (opcional) | Cascade desde User · Restrict desde Course |
| `OfficialSource` | OfficialSourceId, Name, Url | 1–N con Course, CostItem, Requirement | — |
| `Course` | CourseId, Name, SchoolName, City, WeeklyHours, WeeklyPriceEur, Description, IsActive, OfficialSourceId?, LastVerifiedDate? | N–1 OfficialSource | Restrict |
| `AgencyService` | AgencyServiceId, Name, Description, PriceEur, IsActive | — | — |
| `CostItem` | CostItemId, Name, Description, AmountEur, CostType, IsPerWeek, IsMandatory, IsActive, OfficialSourceId?, LastVerifiedDate? | N–1 OfficialSource | Restrict |
| `Requirement` | RequirementId, Title, Description, Stage, SortOrder, IsMandatory, Condition, IsActive, OfficialSourceId?, LastVerifiedDate? | N–1 OfficialSource | Restrict |
| `UserRequirementProgress` | **(UserId, RequirementId)** clave compuesta, IsCompleted, CompletedAt? | N–1 User · N–1 Requirement | Cascade desde User · Restrict desde Requirement |
| `UserDocument` | UserDocumentId, UserId, RequirementId?, Name, Status, Notes, UpdatedAt | N–1 User · N–1 Requirement (opcional) | Cascade desde User · Restrict desde Requirement |
| `BudgetEstimate` | BudgetEstimateId, UserId, CourseId?, Weeks, TotalPaymentsEur, TotalFundsEur, CreatedAt | N–1 User · N–1 Course (opcional) · 1–N Lines | Cascade desde User · Restrict desde Course |
| `BudgetEstimateLine` | BudgetEstimateLineId, BudgetEstimateId, Concept, AmountEur, CostType | N–1 BudgetEstimate | Cascade desde BudgetEstimate |
| `AdvisorRequest` | AdvisorRequestId, UserId?, FullName, Email, Phone?, Message, Status, CreatedAt | N–1 User (opcional) | SetNull desde User |
| `AppSetting` | **Key (PK, texto)**, Value, UpdatedAt | — | — |

Todas las columnas de dinero son `decimal(18,2)` (18 dígitos en total, 2 decimales: exacto, sin errores de redondeo como `float`).

### 3.3 Diagrama entidad–relación

```mermaid
erDiagram
    Rol ||--o{ User : "tiene"
    User ||--o| StudentProfile : "tiene"
    Course |o--o{ StudentProfile : "preferido por"
    User ||--o{ UserRequirementProgress : "avanza"
    Requirement ||--o{ UserRequirementProgress : "se marca en"
    User ||--o{ UserDocument : "registra"
    Requirement |o--o{ UserDocument : "vinculado a"
    User ||--o{ BudgetEstimate : "guarda"
    Course |o--o{ BudgetEstimate : "usado en"
    BudgetEstimate ||--|{ BudgetEstimateLine : "contiene"
    User |o--o{ AdvisorRequest : "envía"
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
```

*(Se ve como diagrama en VS Code con la extensión de Mermaid, en GitHub o en mermaid.live.)*

### 3.4 Reglas de integridad
- **Email único** (índice único `IX_Users_Email`): no puede haber dos cuentas con el mismo correo.
- **Restrict en catálogos** (Course, CostItem, Requirement, OfficialSource, Rol): la BD **impide** borrar un registro si otro lo usa. Así no se rompen los perfiles, progresos ni presupuestos de los usuarios.
- **Cascade solo desde User:** si se borra un usuario se borran su perfil, progreso, documentos y presupuestos (son "suyos" y no tienen sentido sin él). Las líneas de presupuesto se borran con su presupuesto.
- **SetNull en AdvisorRequest:** si se borrara un usuario, la solicitud se conserva como historial de la agencia.
- **Desactivar en vez de borrar:** los registros del catálogo tienen `IsActive`. En el panel Admin, "Eliminar" un elemento en uso lo **desactiva** (`IsActive = false`): deja de aparecer para nuevos cálculos, pero los datos históricos siguen intactos. Es más seguro que el borrado físico y permite reactivarlo.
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

### 4.12 Pantallas, rutas y roles (planificado)

| Pantalla | Ruta (/Controlador/Acción) | Rol |
|---|---|---|
| Inicio público | `/Home/Index` | Todos |
| Login | `/Access/Login` | Visitante |
| Registro | `/Access/Register` | Visitante |
| Cerrar sesión | `/Access/Logout` (POST) | Logueado |
| Acceso denegado | `/Access/Denied` | Todos |
| Dashboard | `/Dashboard/Index` | Logueado |
| Perfil (ver / editar) | `/Profile/Index`, `/Profile/Edit` | Logueado |
| Calculadora | `/Budget/Index` (GET formulario, POST calcular) | Logueado |
| Guardar presupuesto | `/Budget/Save` (POST) | Logueado |
| Mis presupuestos | `/Budget/List`, `/Budget/Details/{id}` | Logueado (solo los propios) |
| Exportar CSV | `/Budget/ExportCsv/{id}` | Logueado (solo los propios) |
| Checklist | `/Checklist/Index`, `/Checklist/Toggle` (POST) | Logueado |
| Documentos | `/Documents/Index`, `Create`, `Edit/{id}`, `Delete/{id}`, `GenerateSuggested` (POST) | Logueado (solo los propios) |
| Contactar asesor | `/AdvisorRequests/Create` | Logueado |
| Panel Admin | `/Admin/Index` | Admin |
| Fuentes oficiales (CRUD) | `/OfficialSources/...` | Admin |
| Cursos (CRUD) | `/Courses/...` | Admin |
| Servicios (CRUD) | `/AgencyServices/...` | Admin |
| Costos (CRUD) | `/CostItems/...` | Admin |
| Requisitos (CRUD) | `/Requirements/...` | Admin |
| Tipo de cambio | `/Admin/Settings` | Admin |
| Usuarios | `/Admin/Users` | Admin |
| Solicitudes al asesor | `/AdvisorRequests/Index`, `/AdvisorRequests/MarkAttended/{id}` (POST) | Admin |

*"Logueado" = cualquier usuario con sesión (`[Authorize]`). Las rutas finales pueden ajustarse levemente al implementarlas; se actualizará esta tabla.*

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
- Los enlaces del menú a Perfil, Presupuesto, Checklist, Documentos y Contactar asesor dan **404** hasta que se construyan en los Sprints 3, 5 y 6.
- Los % del dashboard son 0 (placeholder) hasta los Sprints 3 y 5.
- En la BD local quedó el usuario de prueba `prueba2119@rutaeuropa.test`, creado por las pruebas. Es inofensivo y desaparece al recrear la BD en el Sprint 8.

---

## Anexos

### A. Usuarios de prueba (SOLO DESARROLLO)
> ⚠ **SOLO DESARROLLO.** Estas contraseñas son públicas y solo existen para probar localmente. Se guardan **hasheadas** en la BD.

| Rol | Email | Contraseña |
|---|---|---|
| Admin | `admin@rutaeuropa.test` | `Admin123!` |
| Student | `estudiante@rutaeuropa.test` | `Estudiante123!` |

El estudiante demo tiene un perfil parcial (Cochabamba, estudiante universitario, 25 semanas).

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

*(Se ampliará en los siguientes sprints.)*

### C. Cómo correr el proyecto desde cero
1. Requisitos: .NET SDK 10, SQL Server LocalDB (viene con Visual Studio), herramienta `dotnet-ef`.
2. `dotnet tool install --global dotnet-ef --version 10.0.*` (una sola vez).
3. En la carpeta raíz: `dotnet build`.
4. `dotnet ef database update --project RutaEuropa` → crea la BD `DBRutaEuropa` con todas las tablas.
5. `dotnet run --project RutaEuropa --launch-profile http` → abrir `http://localhost:5073`.
