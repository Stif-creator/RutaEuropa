# Ruta Europa — Bitácora de desarrollo

**Sistema web de planificación y acompañamiento para estudiantes bolivianos que desean estudiar inglés en Irlanda**

| | |
|---|---|
| **Equipo** | Stif Lazo Barreto · Franz Villaroel Jattaco |
| **Carrera** | Ingeniería de Sistemas (2º año) |
| **Tecnología** | ASP.NET Core MVC (net10.0) + Razor + Entity Framework Core + SQL Server LocalDB |
| **Entrega final** | 8 de diciembre de 2026 |
| **Estado** | Sprint 0 terminado |

> ⚠ **Aviso legal:** Ruta Europa es una plataforma **informativa**. No garantiza la obtención de visas ni resultados migratorios. Toda la información debe verificarse en fuentes oficiales.

---

## Índice

1. [Sección 1 – Alcance y requisitos](#sección-1--alcance-y-requisitos)
2. [Sección 2 – Decisiones técnicas](#sección-2--decisiones-técnicas)
3. Sección 3 – Modelo de datos *(Sprint 1)*
4. Sección 4 – Prototipos de interfaz *(Sprint 1)*
5. [Sección 5 – Sprints](#sección-5--sprints)
   - [Sprint 0 — Definición del alcance y arranque](#sprint-0--definición-del-alcance-y-requisitos--arranque-del-proyecto)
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

## Anexos

### A. Usuarios de prueba (SOLO DESARROLLO)
*Se crearán en el Sprint 1 con el seeder.*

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

*(Se ampliará con FK, claim, autorización, etc. en los siguientes sprints.)*

### C. Cómo correr el proyecto desde cero
1. Requisitos: .NET SDK 10, SQL Server LocalDB (viene con Visual Studio), herramienta `dotnet-ef`.
2. `dotnet tool install --global dotnet-ef --version 10.0.*` (una sola vez).
3. En la carpeta raíz: `dotnet build`.
4. *(Desde el Sprint 1)* `dotnet ef database update --project RutaEuropa`.
5. `dotnet run --project RutaEuropa --launch-profile http` → abrir `http://localhost:5073`.
