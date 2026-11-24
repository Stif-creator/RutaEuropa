# Ruta Europa — Explicación para la clase

**Para qué sirve este documento:** para explicar con mis propias palabras qué hicimos en cada sprint. La parte técnica completa está en `BITACORA_DESARROLLO.md`; aquí todo va en lenguaje simple.

**Equipo:** Stif Lazo Barreto · Franz Villaroel Jattaco

> **Idea general del proyecto en una frase:** Ruta Europa es una página web que ayuda a un boliviano que quiere estudiar inglés en Irlanda a saber **cuánto le va a costar**, **qué papeles necesita** y **en qué orden hacer las cosas**, y le permite pedir ayuda a un asesor.

---

## Índice
- [Sprint 0 — Definir el proyecto y prepararlo](#sprint-0--definir-el-proyecto-y-prepararlo)
- [Sprint 1 — La base de datos](#sprint-1--la-base-de-datos)
- [Sprint 2 — Iniciar sesión, menú y dashboard](#sprint-2--iniciar-sesión-menú-y-dashboard)

---

## Sprint 0 — Definir el proyecto y prepararlo

### 1. Qué construimos
Escribimos qué debe hacer el sistema y qué queda fuera. Después creamos el proyecto vacío, que ya abre una página de inicio, e instalamos las herramientas que vamos a usar.

### 2. La analogía
Es como **antes de construir una casa**. Primero se hace la lista de lo que el dueño quiere: tres cuartos, un baño, sin piscina. Después se limpia el terreno y se llevan las herramientas. Todavía no hay paredes, pero ya se sabe qué se va a construir y ya se puede empezar.

### 3. Cómo explicarlo en 1 minuto
> "En el Sprint 0 definimos el alcance. El sistema es solo para bolivianos que van a Irlanda a estudiar inglés. Hicimos la lista de lo que debe hacer: registrarse, llenar un perfil, calcular un presupuesto, seguir un checklist de requisitos, anotar documentos, contactar a un asesor y tener un panel para el administrador. También anotamos lo que **no** va a hacer, como cobrar pagos o tramitar visas de verdad. Después creamos el proyecto con la misma estructura que vimos en clase: ASP.NET Core MVC con Entity Framework y SQL Server. Instalamos los paquetes necesarios y comprobamos que el proyecto compila y abre en el navegador. Desde el principio llevamos una bitácora donde anotamos cada paso y cada decisión."

### 4. Qué mostrar en vivo
1. Abrir la carpeta del proyecto y mostrar la estructura: `Controllers/`, `Models/`, `Views/` (es "MVC", igual que en clase).
2. Abrir `docs/BITACORA_DESARROLLO.md` y mostrar la **Sección 1**: la tabla de requisitos funcionales (RF-01, RF-02…) y la lista "Fuera de alcance".
3. En la terminal, dentro de la carpeta `RutaEuropa`, escribir `dotnet run --launch-profile http`.
4. Abrir el navegador en `http://localhost:5073`. Se ve la página de bienvenida de la plantilla: **el proyecto funciona**.
5. Abrir `appsettings.json` y mostrar la línea de la conexión a la base de datos `DBRutaEuropa`.

### 5. Palabras clave
- **Alcance** = lo que el sistema sí hace y lo que no hace.
- **Requisito funcional** = algo que el usuario puede hacer (por ejemplo, "registrarse").
- **Requisito no funcional** = una cualidad del sistema (por ejemplo, "las contraseñas se guardan de forma segura").
- **MVC** = forma de ordenar el código en tres partes: Modelo (los datos), Vista (lo que se ve) y Controlador (el que coordina).
- **Paquete NuGet** = una "pieza" ya hecha por otros que agregamos al proyecto, como una app que se instala en el celular.
- **Compilar** = revisar y traducir el código para que la computadora lo pueda ejecutar. Si hay errores, no arranca.

### 6. Preguntas probables de la ingeniera
**P1: ¿Por qué solo Bolivia → Irlanda y solo cursos de inglés?**
R: Porque el tiempo es corto. Preferimos hacer bien un caso completo y que funcione de principio a fin. El diseño permite agregar otros países más adelante.

**P2: ¿Por qué usaron MVC y no Razor Pages, si el miniperfil dice Razor Pages?**
R: MVC es lo que aprendimos en clase con el proyecto de ejemplo. Así podemos explicar cada parte. Igual usamos Razor, que es la forma de escribir las páginas (`.cshtml`). Si usted pide Razor Pages puro, lo adaptamos.

**P3: ¿Por qué agregaron un paquete extra (`Pkcs`) que no estaba en la guía?**
R: Al compilar salía una advertencia de seguridad. Una pieza que viene escondida dentro del paquete de SQL Server tenía una falla conocida. Agregamos la versión corregida, igual que en el proyecto de referencia de clase, y la advertencia desapareció. Quedó anotado en la bitácora como excepción.

---

## Sprint 1 — La base de datos

### 1. Qué construimos
Diseñamos y creamos la **base de datos** con sus 14 tablas: usuarios, perfiles, cursos, costos, requisitos, presupuestos y más. También la llenamos automáticamente con datos de ejemplo para poder probar. Además dibujamos en texto cómo se van a ver las pantallas.

### 2. La analogía
La base de datos es como un **archivero con carpetas**, y cada carpeta es una tabla: "Usuarios", "Cursos", "Requisitos"… Las **relaciones** son como notas que dicen "este presupuesto pertenece a Juan" o "este requisito viene de tal página oficial". El **seeder** es como llenar el archivero con fichas de muestra antes de abrir la oficina, para que la gente vea cómo funciona. Esas fichas llevan un sello grande que dice "EJEMPLO".

### 3. Cómo explicarlo en 1 minuto
> "En el Sprint 1 hicimos la base de datos con el método *Code First* que vimos en clase. Primero escribimos clases en C#, como `User`, `Course` o `Requirement`. Luego Entity Framework las convirtió en tablas con una **migración**, que es como una receta para crear las tablas. En total son 14 tablas. Pusimos reglas para que los datos no se rompan: no puede haber dos usuarios con el mismo correo, y no se puede borrar un curso si alguien lo está usando (en ese caso se desactiva). Un costo puede ser un **pago** o **fondos que hay que demostrar**, y eso queda marcado para no mezclarlos nunca. Las contraseñas no se guardan tal cual, sino como un código irreconocible llamado *hash*. Al arrancar, el sistema carga datos de ejemplo que dicen 'EJEMPLO – SIN VERIFICAR', porque no queremos inventar datos oficiales. Si se arranca dos veces, no se duplican."

### 4. Qué mostrar en vivo
1. Abrir la carpeta `Models/` y mostrar una clase, por ejemplo `Course.cs`: cada propiedad es una columna, y los `[Required]` y `[Range]` son las reglas con mensajes en español.
2. Abrir `Data/AppDbContext.cs` y mostrar la lista de `DbSet` (cada una es una tabla) y alguna regla, por ejemplo `HasIndex(u => u.Email).IsUnique()` (correo único).
3. En Visual Studio: **Ver → Explorador de objetos de SQL Server → (localdb)\MSSQLLocalDB → Bases de datos → DBRutaEuropa → Tablas**. Se ven las 14 tablas.
4. Clic derecho en la tabla `CostItems` → **Ver datos**. Se ven los 8 costos de ejemplo, cada uno con "EJEMPLO – SIN VERIFICAR" y con su tipo (1 = pago, 2 = fondos).
5. Abrir la tabla `Users` → **Ver datos**. La columna `PasswordHash` tiene un código largo (`AQAAAAIA…`) y **no** la contraseña real.
6. Abrir `docs/BITACORA_DESARROLLO.md`, Sección 3, y mostrar el diagrama de la base de datos (en VS Code con la extensión de Mermaid se ve dibujado). En la Sección 4 están los bocetos de las pantallas.

### 5. Palabras clave
- **Tabla** = una "carpeta" de la base de datos con filas (registros) y columnas (datos).
- **Clave primaria (PK)** = el número único de cada fila, como el número de carnet.
- **Clave foránea (FK)** = una columna que "apunta" a otra tabla, como escribir el carnet del dueño en una factura.
- **Migración** = receta que le dice a la base de datos qué tablas crear o cambiar.
- **Hash** = convertir la contraseña en un código que no se puede volver atrás. Es como una huella digital: sirve para comprobar, pero no se puede "desarmar".
- **Seeder** = código que carga datos de ejemplo al arrancar, sin repetirlos.

### 6. Preguntas probables de la ingeniera
**P1: ¿Por qué una base de datos relacional y no otra cosa?**
R: Porque nuestros datos están muy conectados: un usuario tiene un perfil, presupuestos y documentos, y cada requisito tiene su fuente oficial. Una base relacional cuida esas conexiones (no deja guardar un presupuesto de un usuario que no existe) y facilita sumar montos para el presupuesto. Además es lo que vimos en clase.

**P2: ¿Por qué no borran los cursos o requisitos, sino que los "desactivan"?**
R: Si borráramos un curso, los presupuestos o perfiles que lo usan quedarían "huérfanos" o se romperían. Al desactivarlo, deja de aparecer para cálculos nuevos, pero lo que ya se guardó sigue intacto. Y si fue un error, se puede reactivar.

**P3: ¿Por qué hicieron las tablas con código (Code First) y no directamente con SQL?**
R: Porque así lo enseña la guía de clase. Además, las tablas quedan siempre iguales a las clases del programa. Cada cambio queda guardado como una migración, como un historial de versiones, y cualquier compañero puede recrear la base con un solo comando: `dotnet ef database update`.


---

## Sprint 2 — Iniciar sesión, menú y dashboard

### 1. Qué construimos
Ahora la gente puede **registrarse, entrar y salir** del sistema. Cada tipo de usuario ve **su propio menú** (estudiante o administrador). También hicimos la página de inicio y un primer dashboard con el resumen del estudiante.

### 2. La analogía
Es como entrar a un **edificio con recepción**:
- **Registrarse** es pedir tu credencial en recepción. **Iniciar sesión** es mostrarla y recibir una **pulsera** (la *cookie*) para no tener que mostrar la credencial en cada puerta.
- La pulsera dice tu nombre y si eres "estudiante" o "administrador" (son los *claims*).
- Algunas puertas dicen "Solo personal": si tu pulsera es de estudiante, el guardia te muestra el cartel **"Acceso denegado"**.
- **Salir** es devolver la pulsera.
- La recepción nunca guarda tu clave escrita, sino una **huella** de ella (el *hash*).

### 3. Cómo explicarlo en 1 minuto
> "En el Sprint 2 hicimos el inicio de sesión con cookies, como en clase, pero más seguro. Al registrarse, el sistema crea siempre un usuario **estudiante**: nadie puede hacerse administrador desde el formulario. La contraseña se guarda como *hash*, no como texto. Al entrar, el sistema compara el hash y, si coincide, entrega una cookie con los datos del usuario: su número de id, su nombre, su correo y su rol. Hay dos ideas importantes. **Autenticación** es saber *quién eres*. **Autorización** es decidir *qué puedes hacer*. Por eso el panel de administración tiene `[Authorize(Roles="Admin")]`: si un estudiante escribe esa dirección a mano, ve 'Acceso denegado'. Todos los formularios llevan un token oculto que evita que otra página los envíe en nombre del usuario. El menú cambia según el rol, y en el pie de todas las páginas está el aviso legal."

### 4. Qué mostrar en vivo
1. Ejecutar `dotnet run --launch-profile http` (dentro de la carpeta `RutaEuropa`) y abrir `http://localhost:5073`. Se ve la portada y el menú **Inicio · Entrar · Registrarse**, con el aviso legal abajo.
2. Clic en **Registrarse**:
   - primero poner la contraseña `abc` → sale el mensaje "debe tener al menos 8 caracteres";
   - después completar bien (por ejemplo `Clave1234`) → "¡Cuenta creada!".
3. **Entrar** con esa cuenta → aparece "Hola, …" y el menú de estudiante.
4. Escribir a mano en la barra: `http://localhost:5073/Admin` → **Acceso denegado**.
5. **Salir** y entrar como `admin@rutaeuropa.test` / `Admin123!` → va directo al **Panel administrativo** y el menú cambia.
6. En Visual Studio, abrir la tabla `Users` → **Ver datos**. La contraseña aparece como un código largo (`AQAAAAIA…`), nunca como el texto.
7. (Opcional) Abrir el código de `AccessController.cs` y mostrar dónde se crean los 4 *claims*.

### 5. Palabras clave
- **Autenticación** = comprobar quién eres (correo + contraseña).
- **Autorización** = decidir a qué páginas puedes entrar según tu rol.
- **Cookie** = la "pulsera" que el navegador guarda y muestra en cada página para que el sistema sepa que ya entraste.
- **Claim** = un dato escrito en la pulsera: tu id, nombre, correo y rol.
- **Rol** = el tipo de usuario (Estudiante o Administrador).
- **Token antiforgery** = un código secreto escondido en cada formulario. Si no viene, el sistema rechaza el envío. Así otra página no puede enviar formularios haciéndose pasar por ti.

### 6. Preguntas probables de la ingeniera
**P1: ¿Qué diferencia hay entre autenticación y autorización?**
R: Autenticación es comprobar *quién* eres, con el login. Autorización es decidir *qué* puedes hacer una vez dentro. Por ejemplo, un estudiante está autenticado, pero no está autorizado para el panel de administración.

**P2: ¿Por qué el mensaje de error dice solo "Credenciales inválidas" y no "el correo no existe"?**
R: Si dijéramos "ese correo no existe", un atacante podría probar correos hasta descubrir cuáles están registrados. Con un mensaje igual para todo no se revela nada.

**P3: ¿Por qué no usaron ASP.NET Identity, si ya viene hecho?**
R: Identity es más grande y crea muchas tablas que no necesitamos. Usamos lo que vimos en clase (cookies + tablas `Users` y `Rols`) y lo mejoramos en lo importante: contraseñas con hash, token en todos los formularios y el id real del usuario en la cookie. Así podemos explicar cada línea.

---

## Si algo falla antes de la presentación

**Síntoma:** al pulsar la flecha verde en Visual Studio sale *"Error occurred during LocalDB instance startup"* o la página no abre.

**En simple:** LocalDB es un "mini SQL Server" que se enciende solo cuando la app lo necesita. A veces no logra encenderse. Es como un motor que no arranca a la primera.

**Qué hacer, en orden:**
1. Abrir PowerShell y ejecutar `sqllocaldb stop MSSQLLocalDB` y después `sqllocaldb start MSSQLLocalDB`.
2. En Visual Studio usar **Depurar → Iniciar sin depurar (Ctrl+F5)**.
3. Cerrar Visual Studio del todo, volver a abrir `RutaEuropa.slnx` y ejecutar.
4. Plan B para la demo: en una terminal, `dotnet run --project RutaEuropa --launch-profile http` y abrir `http://localhost:5073`.

**Si la ingeniera pregunta qué pasó:** "LocalDB es un SQL Server pequeño que se enciende solo, *dentro* del primer programa que lo usa. Lo habíamos encendido desde otra herramienta (la terminal de pruebas) y Visual Studio no podía usar esa instancia ni encender otra. En el Visor de eventos de Windows vimos el error 575. Al cerrar y reabrir Visual Studio, LocalDB arrancó desde la app y todo funcionó. La app y la base de datos estaban bien: el problema era del entorno."
