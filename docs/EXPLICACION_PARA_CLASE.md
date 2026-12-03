# Ruta Europa — Explicación para la clase

**Para qué sirve este documento:** para explicar con mis propias palabras qué hicimos en cada sprint. La parte técnica completa está en `BITACORA_DESARROLLO.md`; aquí todo va en lenguaje simple.

**Equipo:** Stif Lazo Barreto · Franz Villaroel Jattaco

> **Idea general del proyecto en una frase:** Ruta Europa es una página web que ayuda a un boliviano que quiere estudiar inglés en Irlanda a saber **cuánto le va a costar**, **qué papeles necesita** y **en qué orden hacer las cosas**, y le permite pedir ayuda a un asesor.

---

## Índice
- [Sprint 0 — Definir el proyecto y prepararlo](#sprint-0--definir-el-proyecto-y-prepararlo)
- [Sprint 1 — La base de datos](#sprint-1--la-base-de-datos)
- [Sprint 2 — Iniciar sesión, menú y dashboard](#sprint-2--iniciar-sesión-menú-y-dashboard)
- [Sprint 3 — Mi perfil y la calculadora de presupuesto](#sprint-3--mi-perfil-y-la-calculadora-de-presupuesto)
- [Sprint 4 — El panel del administrador](#sprint-4--el-panel-del-administrador)
- [Sprint 5 — Mi plan de viaje, mis documentos y el nuevo diseño](#sprint-5--mi-plan-de-viaje-mis-documentos-y-el-nuevo-diseño)
- [Sprint 6 — Todo conectado: el asesor y el recorrido completo](#sprint-6--todo-conectado-el-asesor-y-el-recorrido-completo)
- [Mejoras del equipo — Bloque 1](#mejoras-del-equipo--bloque-1-un-perfil-más-claro-y-confirmar-antes-de-salir)
- [Mejoras del equipo — Bloque 2](#mejoras-del-equipo--bloque-2-subir-cada-documento-y-que-el-asesor-lo-revise)
- [Mejoras del equipo — Bloque 3](#mejoras-del-equipo--bloque-3-chatear-con-el-asesor-y-recibir-avisos)
- [Mejoras del equipo — Bloque 4](#mejoras-del-equipo--bloque-4-tres-roles-el-panel-del-admin-y-la-auditoría)
- [Mejoras del equipo — Bloque 5](#mejoras-del-equipo--bloque-5-dólar-real-chat-en-grupo-y-entrar-con-la-huella)
- [Sprint 7 — Probar todo como lo haría la ingeniera](#sprint-7--probar-todo-como-lo-haría-la-ingeniera)
- [Sprint 8 — Dejarlo listo para entregar](#sprint-8--dejarlo-listo-para-entregar)
- [Migración a la nube — Supabase](#migración-a-la-nube--la-base-de-datos-y-los-pdf-en-supabase)
- [Mejora — Entrar como en Teams](#mejora--entrar-como-en-teams-correo-y-luego-huella-o-contraseña)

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

## Sprint 3 — Mi perfil y la calculadora de presupuesto

### 1. Qué construimos
El estudiante puede llenar **su perfil**, y el dashboard le muestra qué porcentaje tiene completo. Además hay una **calculadora** que estima cuánto pagará y cuánto dinero debe poder demostrar. Los presupuestos se pueden guardar, ver después y descargar en CSV para Excel.

### 2. La analogía
La calculadora es como la **cotización de un viaje en una agencia**. Te entregan dos papeles distintos:
- **"Lo que vas a pagar"**: el curso, el pasaje, el alojamiento… Es dinero que sale de tu bolsillo.
- **"Lo que debes mostrar en tu cuenta"**: dinero que no gastas, pero que tienes que demostrar que tienes, como cuando el banco te pide un saldo mínimo.

Si sumáramos los dos papeles, el estudiante creería que el viaje cuesta mucho más de lo real. Por eso **nunca se suman**.

Guardar un presupuesto es como **sacarle una foto a la cotización**: si mañana sube el precio del curso, tu foto no cambia.

### 3. Cómo explicarlo en 1 minuto
"En el perfil el estudiante pone sus datos. El sistema cuenta cuántos de los 7 datos importantes llenó y muestra el porcentaje en el dashboard. En la calculadora elige curso, semanas y servicios. El servidor lee los precios de la base de datos y los pasa a una clase simple, `BudgetCalculator`, que suma por separado los **pagos** y los **fondos a demostrar**. Al guardar, copiamos cada concepto y monto en otra tabla: es una foto que no cambia aunque el Admin cambie los precios. Cada presupuesto solo lo ve su dueño: si otro usuario cambia el número en la URL, recibe 'no encontrado'."

### 4. Qué mostrar en vivo
1. Entrar como `estudiante@rutaeuropa.test` / `Estudiante123!`. En el dashboard se ve el **% de perfil**.
2. **Perfil → Editar perfil**. Poner 60 semanas → aparece "Las semanas de curso deben estar entre 1 y 52". Poner 20 y una fecha de nacimiento normal → **Guardar** → "Tu perfil se guardó correctamente".
3. Volver al dashboard: el % subió.
4. **Presupuesto**: el curso y las semanas ya vienen del perfil. Marcar un servicio y "Fondos para imprevistos" → **Calcular**.
5. Mostrar los **dos bloques**: 💳 Pagos y 🏦 Fondos, cada uno con su total, y las insignias "⚠ Sin verificar".
6. **Guardar presupuesto** → se abre el detalle. Pulsar **Descargar CSV** y abrirlo en Excel.
7. **Mis presupuestos** → aparece en la lista.
8. Salir, entrar como Admin y escribir `http://localhost:5073/Budget/Details/1` → **no encontrado** (no es suyo).

### 5. Palabras clave
- **ViewModel** = un formulario a medida. Solo trae los campos que el usuario puede tocar (el perfil no trae el id del usuario).
- **Validación** = las reglas que revisan los datos antes de guardar (semanas de 1 a 52, fecha de nacimiento no futura).
- **Servicio (`Services/`)** = una clase que solo hace cuentas. No sabe nada de pantallas ni de la base de datos.
- **Foto (snapshot)** = copia de los montos en el momento de guardar.
- **LINQ group by** = agrupar filas y sumarlas, como "subtotales" en Excel.
- **CSV** = un archivo de texto con columnas separadas por `;` que Excel abre como tabla.

### 6. Preguntas probables de la ingeniera
**P1: ¿Por qué no muestran un solo "total del viaje"?**
R: Porque son dos cosas distintas. Los pagos son dinero que gastas. Los fondos son dinero que debes **tener**, pero no gastas. Si los sumáramos, el total sería engañoso. Por eso el código ni siquiera tiene una variable de "total general".

**P2: ¿Qué pasa si alguien modifica el precio en el navegador antes de guardar?**
R: No sirve de nada. Del formulario solo llegan los **ids** y las semanas. Al guardar, el servidor vuelve a leer los precios de la base de datos y vuelve a calcular.

**P3: ¿Por qué copian los montos en `BudgetEstimateLine` en vez de leerlos del curso cada vez? (¿por qué así y no de otra forma?)**
R: Porque el presupuesto es un registro histórico. Si el Admin sube el precio del curso la semana que viene, el estudiante debe seguir viendo lo que calculó ese día. Si los leyéramos del curso cada vez, los presupuestos viejos cambiarían solos.

---

## Sprint 4 — El panel del administrador

### 1. Qué construimos
Un panel para que la agencia cambie precios, cursos, costos, requisitos y fuentes oficiales **desde la web, sin tocar código**. Cada dato puede marcarse como "verificado" con su fuente y su fecha.

### 2. La analogía
El panel es como la **pizarra de precios de un restaurante**. El dueño cambia los precios en la pizarra y los meseros (la calculadora) cobran con el precio nuevo. Nadie tiene que reimprimir el menú (recompilar el programa).

Si un plato ya no se ofrece, no se borra de las cuentas viejas de los clientes: solo se **tacha de la pizarra** (se desactiva). Así, las cuentas que ya se cobraron siguen intactas.

### 3. Cómo explicarlo en 1 minuto
"Solo el rol Admin puede entrar: cada controlador tiene `[Authorize(Roles="Admin")]`. Hicimos primero el CRUD de Cursos, bien explicado, y copiamos el mismo patrón en Costos, Servicios, Requisitos y Fuentes. Al editar no guardamos lo que manda el formulario tal cual: buscamos el registro por su id y copiamos campo por campo, así nadie puede cambiar otro registro. Si un curso está en uso por perfiles o presupuestos, el botón Eliminar lo **desactiva** en vez de borrarlo. Una fuente oficial en uso directamente no se puede borrar. Y para marcar un dato como verificado hay que indicar de qué fuente salió."

### 4. Qué mostrar en vivo
1. Entrar como `admin@rutaeuropa.test` / `Admin123!` → **panel** con contadores y el aviso de datos sin verificar.
2. **Catálogo → Costos → Editar "Alojamiento"**: cambiar 250 por 260 → Guardar.
3. En otra pestaña, como estudiante → **Presupuesto → Calcular** → el alojamiento ya sale con 260. *(Luego volver a 250.)*
4. **Cursos → Editar** → elegir la fuente → **Marcar como verificado hoy** → en la lista aparece "✔ Verificado". *(Luego dejarlo sin fecha, porque son datos de ejemplo.)*
5. **Cursos → Eliminar "Inglés Intensivo"** → mensaje amarillo: "está en uso, se desactivó". Filtro **Inactivos** → ahí está. Editar → Activo → vuelve.
6. **Fuentes → Eliminar** una en uso → "no se puede eliminar".
7. Como estudiante, escribir `http://localhost:5073/Courses` → **Acceso denegado**.

### 5. Palabras clave
- **CRUD** = Crear, Ver, Editar y Eliminar.
- **Rol Admin** = el único que puede entrar al panel (`[Authorize(Roles="Admin")]`).
- **Desactivar** = "tachar" un dato: deja de usarse, pero no se pierde.
- **Fuente oficial + fecha de verificación** = de dónde salió el dato y cuándo se comprobó.
- **Lista blanca** = solo se guardan los campos permitidos del formulario.
- **Punto decimal** = la app usa `199.50` para que el navegador y el servidor lean igual los precios.

### 6. Preguntas probables de la ingeniera
**P1: ¿Por qué desactivan en vez de borrar? (¿por qué así y no de otra forma?)**
R: Porque hay datos de estudiantes que apuntan a ese curso: su perfil y sus presupuestos. Si lo borráramos, esos datos quedarían "colgando" (y la base de datos, con las claves foráneas `Restrict`, ni siquiera lo permitiría). Al desactivarlo, deja de salir en la calculadora, pero el historial sigue intacto y se puede reactivar.

**P2: ¿Qué pasa si un estudiante escribe la dirección `/Courses/Delete/1` a mano?**
R: Lo manda a "Acceso denegado". No basta con esconder el menú: el controlador mismo pide el rol Admin. Lo probamos con todas las direcciones del panel, incluso enviando el formulario de borrar directamente.

**P3: ¿Cómo saben que un precio es real?**
R: Cada curso, costo y requisito tiene una **fuente oficial** y una **fecha de verificación**. Si no tiene fecha, sale "⚠ Sin verificar". Para poner la fecha, el sistema exige elegir la fuente. Los datos sembrados son de ejemplo y por eso todos salen sin verificar.

---

## Sprint 5 — Mi plan de viaje, mis documentos y el nuevo diseño

### 1. Qué construimos
Un **plan de viaje** (checklist) que muestra a cada estudiante **solo los requisitos que le tocan según su perfil**, y que guarda lo que va marcando. También una sección para controlar sus **documentos**. Y le dimos a toda la página un **diseño nuevo**: menú lateral, banner y tarjetas.

### 2. La analogía
El motor de requisitos es como un **médico que arma la lista de exámenes según el paciente**. A todos les pide análisis de sangre (requisitos "Siempre"), pero solo a los niños les pide la vacuna infantil (menores de edad). Y solo a quien dice que va a hacer deporte le pide el electrocardiograma (planea trabajar). Dos pacientes distintos reciben listas distintas, pero el médico usa siempre las mismas reglas.

### 3. Cómo explicarlo en 1 minuto
"Cada requisito tiene una condición: siempre, solo menores, solo con rechazo de visa o solo si planea trabajar. La clase `RequirementEngine` mira el perfil del estudiante, calcula su edad con la fecha de nacimiento y deja solo los requisitos que le aplican. El checklist los muestra en dos pestañas: antes del viaje y después de llegar. Cada casilla es un pequeño formulario que guarda en la tabla `UserRequirementProgress`, que tiene clave compuesta: un registro por usuario y requisito. El porcentaje se calcula en un solo lugar y lo usan el checklist y el dashboard. En Documentos, un botón crea un documento pendiente por cada requisito, sin repetir."

### 4. Qué mostrar en vivo
1. Entrar como estudiante → **dashboard nuevo**: banner, accesos rápidos y "Tu progreso".
2. **Mi Plan de Viaje** → 4 requisitos antes y 4 después. Marcar "Pasaporte vigente" → se tacha y el % sube.
3. **Mi Perfil → Editar** → fecha de nacimiento 2012 y marcar "rechazo de visa" → volver al plan: aparecen "Autorización para menores" y "Explicación del rechazo". *(Luego dejar el perfil como estaba.)*
4. **Mis Documentos → Generar sugeridos** → aparecen todos como Pendientes. Editar uno a "Listo" → los contadores cambian.
5. Volver al **Inicio** → "Tu progreso" refleja lo hecho.
6. Achicar la ventana → aparece el botón ☰ y el menú se desliza (sirve en celular).

### 5. Palabras clave
- **Requisito condicional** = un requisito que solo aplica a ciertos perfiles.
- **Motor de requisitos** = la clase que decide qué requisitos te tocan.
- **Clave compuesta** = un registro por (usuario, requisito); no se puede repetir.
- **Progreso** = completados ÷ requisitos que te aplican.
- **Metadatos** = información *sobre* el documento (nombre, estado, notas), no el archivo.
- **Diseño responsive** = la página se adapta a la computadora y al celular.

### 6. Preguntas probables de la ingeniera
**P1: ¿Cómo sabe el sistema si el estudiante es menor de edad?**
R: Con la fecha de nacimiento del perfil. `CalculateAge` resta los años y descuenta uno si todavía no cumplió años este año. Si no hay fecha, no mostramos los requisitos de menores, pero el checklist le pide completar ese dato.

**P2: ¿Qué impide que alguien marque un requisito que no le corresponde, o el de otra persona?**
R: El servidor vuelve a calcular la lista de requisitos del usuario antes de guardar. Si el requisito no está en su lista, responde "no encontrado". Y el usuario siempre sale de la cookie, no del formulario, así que nadie puede marcar el progreso de otro.

**P3: ¿Por qué hicieron los íconos y el dibujo del banner ustedes mismos en vez de usar una librería o una foto? (¿por qué así y no de otra forma?)**
R: Por dos reglas del proyecto: no agregar paquetes sin aprobación y no usar material con derechos de autor. Los íconos y la ilustración son SVG, que es dibujo escrito como texto: pesan poco, se ven nítidos en cualquier pantalla y toman los colores de nuestro CSS.

---

## Sprint 6 — Todo conectado: el asesor y el recorrido completo

### 1. Qué construimos
El estudiante puede **escribirle a un asesor** y ver si ya lo atendieron. El Admin ve las consultas y las marca como atendidas. Además, unimos todas las piezas, pusimos **páginas de error amigables** y revisamos la seguridad controlador por controlador.

### 2. La analogía
Es como el **buzón de consultas de una agencia de viajes**. El cliente deja su nota con su nombre ya escrito (porque la agencia lo conoce), y la nota entra en la bandeja "Nuevas". El asesor la lee, llama al cliente y la pasa a la bandeja "Atendidas". El cliente puede ver en qué bandeja está su nota.

Y la revisión de seguridad es como **recorrer el edificio revisando que cada puerta tenga su cerradura**: anotamos puerta por puerta quién puede entrar.

### 3. Cómo explicarlo en 1 minuto
"En Contacto, el formulario ya trae tu nombre, correo y teléfono. Al enviarlo, el servidor guarda la consulta con tu id (sacado de la cookie) y en estado 'Nueva'. El Admin la ve en 'Solicitudes' y la marca como atendida; tú lo ves en 'Mis solicitudes' y en el Inicio. Si alguien entra a una dirección que no existe, ve una página 404 en español en vez de un error en blanco. En seguridad, revisamos los 13 controladores y agregamos dos protecciones: todo formulario POST exige el token aunque olvidemos ponerlo, y si el Admin desactiva una cuenta, esa persona pierde la sesión al instante."

### 4. Qué mostrar en vivo
1. Entrar como `estudiante@rutaeuropa.test` → **Contacto** → los datos ya están llenos → escribir una consulta → **Enviar**. Aparece en "Mis solicitudes" como 🕒 En espera.
2. **Inicio** → la tarjeta de ayuda dice "Tienes 1 consulta esperando respuesta".
3. Salir → entrar como Admin → **Solicitudes** → **Marcar atendida**.
4. Volver como estudiante → la consulta dice ✅ Atendida.
5. Escribir una dirección inventada, por ejemplo `/hola` → página **404** amigable.
6. Entrar como `estudiante2@rutaeuropa.test` (Lucía, 16 años, con rechazo) → **Mi Plan de Viaje** → tiene requisitos que el estudiante demo no tiene.

### 5. Palabras clave
- **Integración** = que todas las partes funcionen juntas en un mismo recorrido.
- **404 / 403 / 500** = "no existe" / "no tienes permiso" / "falló el servidor".
- **Precargar** = llenar el formulario con datos que el sistema ya conoce.
- **Revocar la sesión** = invalidar la cookie de alguien antes de que venza.
- **Filtro global** = una regla que se aplica a todas las páginas a la vez.
- **Datos de demostración** = usuarios y datos de ejemplo para la presentación (siempre marcados como ejemplo).

### 6. Preguntas probables de la ingeniera
**P1: ¿Cómo comprobaron que un usuario no puede ver datos de otro?**
R: Revisamos cada controlador y lo anotamos en una tabla de la bitácora. Todo lo personal (presupuestos, documentos, checklist, consultas) se busca por el id que viene de la cookie, nunca de la URL. Lo probamos cambiando el número en la dirección: siempre responde "no encontrado".

**P2: Si el Admin desactiva una cuenta, ¿qué pasa con la persona que ya estaba conectada?**
R: En cada página que pide, el sistema comprueba en la base de datos que la cuenta siga activa. Si no lo está, cierra su sesión en ese momento. Lo probamos con dos pestañas: una con el estudiante y otra con el Admin.

**P3: ¿Por qué la consulta al asesor no tiene un campo "estado" en el formulario? (¿por qué así y no de otra forma?)**
R: Porque el estado lo decide el sistema, no el estudiante. Si el formulario tuviera ese campo, alguien podría enviar su consulta ya marcada como "Atendida" (sobre-posting). Por eso el ViewModel solo trae nombre, correo, teléfono y mensaje; el servidor pone el usuario, la fecha y el estado "Nueva".


---

## Mejoras del equipo — Bloque 1: un perfil más claro y confirmar antes de salir

### 1. Qué construimos
Mejoramos el perfil: el teléfono ahora se elige con la **bandera del país**, solo pueden usar el sistema **mayores de 18 años**, la fecha de inicio tiene un nombre claro y el sistema **avisa** si alguien quiere trabajar pero eligió pocas semanas de curso. Además, antes de cerrar sesión se pide confirmación.

### 2. La analogía
Es como un **formulario de aerolínea bien hecho**: eliges tu país de una lista con banderitas en vez de escribir "+591" a mano. Si pones una fecha de nacimiento de menor, el sistema no te deja seguir. Y si eliges un vuelo que no te sirve para lo que quieres hacer, te muestra un cartel amarillo: "Ojo, con esto quizá no puedas…", pero la decisión es tuya. La ventana de "¿Cerrar sesión?" es como el "¿Seguro que quieres salir?" de un juego: evita salir por un clic sin querer.

### 3. Cómo explicarlo en 1 minuto
> "Después del Sprint 6 revisamos la app en equipo y anotamos correcciones. Primero, el teléfono: ahora se elige el prefijo de una lista con 12 países y su bandera. Las banderas son dibujos SVG nuestros, porque Windows no muestra los emojis de banderas. Segundo, Ruta Europa es solo para mayores de 18 años: la fecha de nacimiento se pide al registrarse y se valida en el servidor. Por eso desactivamos el requisito para menores, sin borrarlo. Tercero, cambiamos 'Fecha deseada de inicio' por 'Fecha en que quieres empezar tu curso', con una ayuda que explica que es el primer día de clases. Cuarto, si el estudiante quiere trabajar pero elige menos semanas que el mínimo, le mostramos un aviso. Ese mínimo **no** lo escribimos en el código como dato oficial: lo configura el administrador y está marcado 'sin verificar', con el enlace a la página oficial de inmigración. Por último, al cerrar sesión aparece una ventana de confirmación."

### 4. Qué mostrar en vivo
1. Entrar como **Lucía** (`estudiante2@rutaeuropa.test` / `Estudiante123!`) → **Mi perfil**: teléfono con la bandera boliviana y el aviso amarillo de semanas.
2. **Editar perfil** → clic en el botón del prefijo → mostrar la lista con banderas → elegir **Irlanda**.
3. En "Semanas de curso" escribir **30**: el aviso desaparece. Volver a **12**: reaparece (sin recargar la página).
4. Poner una fecha de nacimiento de hace 17 años y guardar → mensaje "Debes ser mayor de 18 años".
5. Clic en **Cerrar sesión** → aparece "¿Cerrar sesión?" → **Cancelar**.
6. Entrar como **Admin** → **Configuración** → mostrar el "25" con el aviso **EJEMPLO – SIN VERIFICAR**.

### 5. Palabras clave
- **Prefijo telefónico** = el código del país que va antes del número (+591 Bolivia, +353 Irlanda).
- **SVG** = un dibujo hecho con código (rectángulos, círculos); se ve nítido en cualquier tamaño.
- **Validación en el servidor** = la comprobación que hace el programa aunque alguien se salte el formulario; la del navegador es solo una ayuda.
- **AppSetting** = un valor de configuración guardado en la base de datos que el Admin puede cambiar sin tocar el código.
- **Aviso vs. bloqueo** = el aviso informa y deja seguir; el bloqueo impide guardar.
- **Ventana modal** = un cuadro que aparece encima de la página y pide una respuesta antes de continuar.

### 6. Preguntas probables de la ingeniera
**P1: ¿Por qué el mínimo de 25 semanas no está fijo en el código?**
R: Porque no queremos presentar un dato migratorio como oficial sin verificarlo. Lo guardamos como configuración: el Admin lo confirma en la fuente oficial y lo cambia sin programar. En pantalla dice "sin verificar".

**P2: ¿Por qué avisan en vez de impedir guardar si eligió pocas semanas?**
R: Porque es una decisión personal del estudiante; quizá no le importa trabajar o tiene otro plan. El sistema le explica la consecuencia para que decida informado.

**P3: ¿Por qué hicieron las banderas con SVG y no con emojis, que es más fácil?**
R: Porque en Windows los emojis de banderas no se ven: aparecen como letras ("BO", "IE"). Con SVG se ven igual en cualquier computadora y no necesitamos ninguna librería ni imagen externa.


---

## Mejoras del equipo — Bloque 2: subir cada documento y que el asesor lo revise

### 1. Qué construimos
Unimos "Mi plan de viaje" y "Mis documentos" en **una sola pantalla**: cada requisito (por ejemplo, "Pasaporte vigente") tiene un botón para **subir el PDF o la foto**. Queda **en revisión** hasta que el asesor lo **aprueba** o lo **rechaza con un mensaje**, y solo los aprobados cuentan para tu avance.

### 2. La analogía
Es como entregar tareas en una **plataforma del colegio**: no basta con decir "ya la hice" (marcar una casilla). Tienes que **subir el archivo**, el profesor lo revisa y te pone ✅ o te lo devuelve con un comentario ("falta la portada, vuelve a enviarlo"). Y los documentos se guardan en un **archivador con llave**, no en un tablón de anuncios: solo tú y el asesor pueden verlos.

### 3. Cómo explicarlo en 1 minuto
> "Antes el estudiante marcaba un requisito como cumplido con una casilla, y nadie comprobaba si era verdad. Ahora el checklist y los documentos son una sola cosa. Cada requisito tiene su botón para subir el documento: PDF, JPG o PNG de hasta 5 MB. Al subirlo queda 'En revisión'. El administrador, que hace de asesor, tiene una pantalla 'Revisar documentos' donde abre el archivo y lo aprueba o lo rechaza; para rechazar es obligatorio escribir qué hay que corregir. El estudiante ve el mensaje, sube otro archivo y vuelve a 'En revisión'. Solo los aprobados cuentan para el porcentaje. Por seguridad, los archivos se guardan **fuera** de la carpeta pública `wwwroot`, con un nombre aleatorio, y solo se pueden abrir si eres el dueño o el administrador. Además revisamos los primeros bytes del archivo para confirmar que de verdad es un PDF o una imagen, y no un programa con la extensión cambiada."

### 4. Qué mostrar en vivo
1. Entrar como **Lucía** → **Plan de viaje y documentos**: ya no hay casillas. Mostrar el recuadro "¿Cómo funciona?".
2. En **Pasaporte vigente** → **Subir documento** → elegir un PDF → aparece ⏳ **En revisión** con el nombre del archivo.
3. (Opcional) Intentar subir un `.txt` renombrado a `.pdf` → "El archivo no parece un PDF…".
4. **Cerrar sesión** → entrar como **Admin** → el panel avisa "1 documento esperando tu revisión" → **Revisar documentos** → abrir el PDF → **Rechazar…** con el mensaje "La foto no se lee".
5. Volver como **Lucía**: ❌ **Rechazado** y el mensaje del asesor → **Reemplazar** con otro archivo.
6. Como **Admin** → **Aprobar**. Como **Lucía**: ✅ **Aprobado** y el progreso subió.

### 5. Palabras clave
- **Subida de archivos (upload)** = enviar un archivo desde tu PC al servidor con un formulario especial (`multipart/form-data`).
- **wwwroot** = la carpeta pública del sitio: todo lo que está ahí se puede abrir escribiendo su dirección.
- **Fuera de wwwroot** = guardado en una carpeta privada; solo el programa decide a quién se lo muestra.
- **Firma del archivo (magic bytes)** = los primeros bytes que dicen qué es de verdad un archivo (un PDF empieza por `%PDF`).
- **GUID** = un código aleatorio enorme que se usa como nombre único del archivo.
- **Flujo de aprobación** = Falta subir → En revisión → Aprobado o Rechazado.

### 6. Preguntas probables de la ingeniera
**P1: ¿Por qué no guardaron los PDF en la base de datos?**
R: Se puede, pero la base crece mucho y se vuelve lenta para respaldar. Lo común es guardar el archivo en el disco y en la base solo sus datos: nombre, tipo, tamaño, fecha y estado. Así la base guarda la información y el disco guarda el archivo.

**P2: ¿Qué pasa si alguien sube un virus renombrado como .pdf?**
R: No pasa el control: revisamos los primeros bytes y, si no empiezan como un PDF, PNG o JPG real, se rechaza. Además el archivo nunca se ejecuta: solo se muestra, y únicamente al dueño y al administrador.

**P3: ¿Por qué el estudiante ya no puede marcar el check él mismo? ¿No era más fácil?**
R: Era más fácil, pero no servía: cualquiera podía marcar "pasaporte vigente" sin tenerlo. Con el documento y la revisión del asesor el avance es **real**, y si algo está mal el estudiante recibe el motivo para corregirlo.


---

## Mejoras del equipo — Bloque 3: chatear con el asesor y recibir avisos

### 1. Qué construimos
Un **chat** dentro de la app entre el estudiante y el asesor, donde los mensajes nuevos aparecen solos, y una **campanita 🔔** de avisos que te dice cuando el asesor te respondió, aprobó o rechazó un documento, o cuando conviene revisar una decisión.

### 2. La analogía
El chat es como **revisar el buzón cada 5 segundos**: la página "se asoma" al servidor y pregunta "¿llegó algo nuevo después del último mensaje que tengo?". Si llegó, lo pone en la pantalla. La campanita es como las **notificaciones del celular**: un número rojo que te dice cuántas cosas no has visto, y al tocarla te lleva a donde pasó.

### 3. Cómo explicarlo en 1 minuto
> "Agregamos un chat entre el estudiante y el asesor. Cada estudiante tiene una conversación; el asesor ve una bandeja con todas, ordenadas por las que tienen mensajes sin leer. Para que sea 'en vivo' sin usar librerías externas, la página consulta al servidor cada 5 segundos pidiendo solo los mensajes nuevos, y el servidor responde en formato JSON. Por seguridad, un estudiante solo puede leer su propia conversación: el sistema usa el id que viene en su cookie, no el que mande la página. Los mensajes se muestran como texto, así que si alguien escribe código, no se ejecuta. Además hay una campanita de avisos: cuando el asesor responde, aprueba o rechaza un documento, el estudiante ve un número rojo. Si el asesor manda varias respuestas seguidas, se crea un solo aviso para no llenar la campanita."

### 4. Qué mostrar en vivo
1. Entrar como **estudiante demo** → la campanita tiene **1** → clic → "Tu asesor te respondió en el chat." → abre el chat de ejemplo.
2. Escribir "¿Cuándo empiezan las clases?" y pulsar **Enter**.
3. Abrir una **ventana de incógnito**, entrar como **Admin** → el panel dice "1 mensaje sin leer" → **Chat con estudiantes** → abrir la conversación → responder.
4. Volver a la ventana del estudiante **sin tocar nada**: en unos segundos aparece la respuesta del asesor. 🎉
5. (Opcional) Como Admin, rechazar un documento → el estudiante ve el aviso con el motivo en la campanita.

### 5. Palabras clave
- **Sondeo (polling)** = preguntar al servidor cada cierto tiempo si hay algo nuevo.
- **JSON** = un formato de texto para enviar datos entre el servidor y el JavaScript (`{"body": "Hola"}`).
- **fetch** = la función de JavaScript que hace esa pregunta al servidor sin recargar la página.
- **ViewComponent** = una "mini vista con su propio código" que se pone en el layout; así la campanita está en todas las páginas.
- **XSS** = un ataque en el que alguien mete código en un mensaje para que se ejecute en la pantalla de otro; lo evitamos mostrando todo como texto.
- **Leído / no leído** = guardamos la fecha en que se leyó un mensaje (`ReadAt`) para contar los pendientes.

### 6. Preguntas probables de la ingeniera
**P1: ¿Por qué no usaron SignalR o WebSockets, que son "tiempo real de verdad"?**
R: El cliente de SignalR es una librería JavaScript externa, y decidimos no usar librerías JS. Con el sondeo cada 5 segundos el estudiante ve la respuesta casi al instante, y es mucho más fácil de explicar y de mantener. Si la app creciera mucho, SignalR sería la mejora natural.

**P2: ¿Cómo evitan que un estudiante lea el chat de otro cambiando el número en la dirección?**
R: Para un estudiante, el servidor ignora el número que viene en la dirección y usa siempre el id guardado en su cookie de sesión. Solo el administrador puede abrir cualquier conversación. Lo probamos: un estudiante que pide el chat de otro recibe una lista vacía.

**P3: ¿Qué pasa si el asesor responde 5 veces seguidas? ¿El estudiante recibe 5 avisos?**
R: No. Antes de crear el aviso revisamos si ya tiene uno igual sin leer; si existe, no se repite. Así la campanita no se llena de lo mismo.


---

## Mejoras del equipo — Bloque 4: tres roles, el panel del Admin y la auditoría

### 1. Qué construimos
Ahora hay **tres roles**: el **estudiante**, el **asesor** (nuevo: atiende el chat, revisa documentos y solicitudes) y el **administrador** (maneja el catálogo y los usuarios, y supervisa). El Admin tiene un **panel general** con los números de todo el sistema y una **auditoría** que muestra quién hizo qué y cuándo.

### 2. La analogía
Es como una **agencia con recepción, asesores y gerente**:
- El **estudiante** es el cliente.
- El **asesor** es quien lo atiende: responde sus preguntas y revisa sus papeles.
- El **gerente (Admin)** no atiende clientes. Pone los precios y los servicios, contrata asesores (crea sus cuentas) y mira los **reportes**.
- La **auditoría** es como el **libro de registro** de la oficina: "10:05 – la asesora Ana aprobó el pasaporte de Juan". No se puede editar, y no anota secretos (ni contraseñas ni el contenido de las conversaciones).

### 3. Cómo explicarlo en 1 minuto
> "Separamos las responsabilidades en tres roles. Cada controlador dice con `[Authorize(Roles = ...)]` quién puede entrar: las pantallas del estudiante son solo para estudiantes, el chat y la revisión de documentos solo para asesores, y el catálogo, los usuarios y la auditoría solo para el administrador. Si alguien intenta entrar a algo que no es suyo, ve 'Acceso denegado'. Cuando un estudiante escribe o sube un documento, todos los asesores reciben un aviso. El administrador tiene un panel con los números de todo el sistema: cuántos estudiantes y asesores hay, cuántos documentos están en revisión, cuántos mensajes sin leer, y la actividad reciente. Además hay una auditoría: cada acción importante (iniciar sesión, aprobar un documento, cambiar un precio, crear un asesor) se guarda con quién la hizo, su rol y la hora. Se puede filtrar y exportar a Excel. Por privacidad, nunca guardamos contraseñas ni el texto de los mensajes."

### 4. Qué mostrar en vivo
1. Entrar como **asesora** (`asesor@rutaeuropa.test` / `Asesor123!`) → mostrar su menú (solo 4 opciones) y su **panel** con pendientes.
2. Escribir a mano `/Courses` → **Acceso denegado** (el asesor no toca precios).
3. Entrar como **Admin** → **Panel general** → mostrar las secciones y la "Actividad reciente".
4. Escribir `/Chat/Inbox` → **Acceso denegado** (el Admin no lee chats).
5. **Auditoría** → filtrar por área "Acceso" y buscar "fallido" (antes, intentar entrar con una contraseña mala para que aparezca) → **Exportar CSV** y abrirlo en Excel.
6. **Usuarios y asesores** → **Crear asesor** → entrar con la cuenta nueva.

### 5. Palabras clave
- **Rol** = el tipo de usuario, que decide qué puede hacer (Estudiante, Asesor, Admin).
- **Autorización por roles** = `[Authorize(Roles = "Advisor")]`: solo entra quien tiene ese rol.
- **Principio de mínimo privilegio** = cada persona tiene acceso solo a lo que necesita para su trabajo.
- **Auditoría** = un registro de quién hizo qué y cuándo, para poder revisar lo que pasó.
- **Panel (dashboard)** = una pantalla de resumen con números y alertas.
- **CSV** = un archivo de texto con columnas separadas por `;` que se abre con Excel.

### 6. Preguntas probables de la ingeniera
**P1: ¿Por qué el administrador no puede leer los chats ni los documentos?**
R: Por privacidad y por el principio de mínimo privilegio: el Admin no lo necesita para su trabajo. Él supervisa con números y con la auditoría; los datos personales del estudiante solo los ven el estudiante y su asesor.

**P2: ¿Por qué la auditoría no guarda el texto de los mensajes ni las contraseñas?**
R: Porque la auditoría debe decir *qué* pasó, no copiar datos sensibles. Si guardara contraseñas o conversaciones, se convertiría en un riesgo en vez de una protección.

**P3: ¿Por qué registraron cada acción a mano con `Auditor.Add` y no con algo automático?**
R: Porque así se ve en el código exactamente qué se registra y con qué texto, y podemos explicarlo línea por línea. Una solución automática sería más corta, pero registraría cosas sin sentido para una persona y sería más difícil de entender.


---

## Mejoras del equipo — Bloque 5: dólar real, chat en grupo y entrar con la huella

### 1. Qué construimos
Tres cosas: el equivalente en bolivianos ahora usa el **dólar paralelo en tiempo real** (el que de verdad se consigue en Bolivia); el chat con los asesores funciona como un **grupo de WhatsApp** con turnos; y se puede **entrar con la huella**, que además el Admin y el asesor deben poner antes de hacer cambios importantes (y luego tienen 30 minutos).

### 2. La analogía
- **Tipo de cambio:** es como preguntar en la casa de cambio de la esquina en vez de mirar el número "oficial" de Google: el sistema consulta cada 10 minutos lo que se está pagando en el mercado.
- **Chat grupal:** como el grupo de WhatsApp de una oficina de atención: el cliente escribe, lo ven todos los que están de turno y el que esté libre responde; todos ven quién contestó.
- **Huella:** como desbloquear el celular con el dedo, pero para la web. La huella se queda en tu teléfono; la página solo recibe una "firma" que prueba que eras tú. Para cambios importantes es como la caja fuerte del banco: pones el dedo y tienes un rato para trabajar.

### 3. Cómo explicarlo en 1 minuto
> "El tipo de cambio oficial en Bolivia es casi 7 bolivianos por dólar, pero en la realidad nadie te cambia a ese precio. Por eso el sistema consulta en internet el dólar paralelo del mercado P2P de Binance, a través de la API pública de CriptoYa, y el cambio euro-dólar del Banco Central Europeo, y los multiplica. Guarda el resultado 10 minutos y, si no hay internet, usa el último dato o el valor manual del administrador. En el chat, cada asesor marca si está en turno; cuando un estudiante escribe, avisamos a los que están en turno, y todos ven la conversación completa y quién respondió. Y para la seguridad usamos WebAuthn, el estándar de las llaves de acceso: el teléfono o la PC guardan una llave secreta que solo se abre con la huella, y nosotros guardamos solo la llave pública para comprobar la firma. El administrador y el asesor deben poner la huella antes de cambiar precios, usuarios o revisar documentos, y después tienen 30 minutos."

### 4. Qué mostrar en vivo
1. **Calculadora** (estudiante) → debajo de los totales: "1 € ≈ Bs. 13,xx · ● En tiempo real" con la fuente.
2. **Chat con mi asesor** → el grupo con los 3 asesores (punto verde = en turno) → escribir. En incógnito, `asesor2@…` ve el aviso y responde; vuelve a la ventana del estudiante: aparece la respuesta con el nombre de Carlos.
3. **Seguridad** (menú del usuario) → **Registrar huella** (Windows Hello o celular). Cerrar sesión → **Entrar con huella**.
4. Como **Admin** → **Cursos** → el sistema pide la huella → arriba aparece "🔓 Verificado · 30 min".

### 5. Palabras clave
- **Dólar paralelo** = el precio real del dólar en la calle (≈ 12 Bs), distinto del oficial (≈ 6,96).
- **API** = una dirección de internet que devuelve datos para que los use otro programa (aquí, las cotizaciones).
- **WebAuthn / passkey** = el estándar para entrar con huella, rostro o PIN sin enviar la huella.
- **Llave pública** = la parte "que se puede mostrar" de un par de llaves; sirve para comprobar firmas.
- **Desafío** = un número al azar que el teléfono firma una sola vez (así una firma vieja no sirve).
- **Verificación de 30 minutos** = después de poner la huella, el Admin o el asesor pueden hacer cambios media hora sin volver a ponerla.

### 6. Preguntas probables de la ingeniera
**P1: ¿Guardan la huella en la base de datos?**
R: No. La huella nunca sale del teléfono o la PC. Guardamos solo una llave pública y comprobamos una firma digital. Aunque alguien robara la base, no tendría ninguna huella.

**P2: ¿El tipo de cambio que muestran es oficial?**
R: No, y lo decimos en pantalla: es una referencia del mercado paralelo (Binance P2P) que es lo que realmente se paga en Bolivia. El administrador puede ponerlo en modo manual si prefiere un valor fijo.

**P3: ¿Por qué hicieron la huella con WebAuthn y no con un lector de huellas conectado a la PC?**
R: Porque WebAuthn funciona con lo que la gente ya tiene (celular, Windows Hello), es el estándar de Google, Microsoft y los bancos, y es más seguro: el servidor nunca toca la huella. Un lector propio obligaría a instalar programas y a guardar datos biométricos, que es justo lo que no se debe hacer.

---

## Sprint 7 — Probar todo como lo haría la ingeniera

### 1. Qué construimos
Una **lista de pruebas** (matriz) que recorre todo el sistema: registro, login, roles, perfil, calculadora, presupuestos, documentos, chat, administración, auditoría y la huella. Se ejecutaron automáticamente y todas pasaron.

### 2. La analogía
Es como la **revisión técnica de un auto** antes de un viaje: una lista de puntos (frenos, luces, llantas) que se revisan uno por uno y se marcan ✅ o ❌.

### 3. Cómo explicarlo en 1 minuto
> "En el Sprint 7 escribimos 51 pruebas con un caso, unos pasos, el resultado esperado y el obtenido. Por ejemplo: que la calculadora dé exactamente 12.980 euros a pagar en 25 semanas y 4.000 de fondos por separado; que si un estudiante cambia el número de un presupuesto en la dirección vea un error 404 y no el presupuesto de otro; que borrar un curso en uso lo desactive. Además probamos la huella con un 'lector simulado' que intenta ataques, como reutilizar una firma, y todos se rechazan. Todo pasó. Lo único que queda manual es probarlo en otro navegador y con una huella real."

### 4. Qué mostrar en vivo
1. Abrir `docs/BITACORA_DESARROLLO.md` → **Sprint 7** → mostrar la **matriz** (ID, caso, esperado, obtenido, estado).
2. Elegir un caso y repetirlo en vivo, por ejemplo **T29**: entrar como Lucía y escribir `/Budget/Details/1` → error 404.

### 5. Palabras clave
- **Prueba funcional** = comprobar que una función hace lo que debe, desde el punto de vista del usuario.
- **Matriz de pruebas** = la tabla con todos los casos y su resultado.
- **Regresión** = volver a probar todo para confirmar que lo nuevo no rompió lo anterior.
- **Caso límite** = probar los extremos (1 semana, 52 semanas, 53 semanas).

### 6. Preguntas probables de la ingeniera
**P1: ¿Cómo probaron la huella si no tienen un lector en todas las PC?**
R: Con un programa en C# que hace lo mismo que un teléfono: crea las llaves y firma. Así probamos 30 casos, incluidos ataques. La prueba con huella real la hacemos en la PC de la presentación.

**P2: ¿Encontraron errores?**
R: Durante el desarrollo sí (por ejemplo, la auditoría del catálogo no se guardaba y el chat desplazaba la página) y los corregimos; están anotados en la bitácora. En la prueba final pasaron los 51 casos.

**P3: ¿Por qué automatizaron las pruebas en vez de probar a mano?**
R: Porque se pueden repetir en un minuto cada vez que cambiamos algo, y no se olvida ningún caso. A mano solo dejamos lo que necesita una persona: otro navegador y la huella real.

---

## Sprint 8 — Dejarlo listo para entregar

### 1. Qué construimos
Limpiamos el código, escribimos el **README** (cómo instalar y correr el proyecto), el **guion de la presentación** con preguntas probables y quién explica qué, y completamos la bitácora con las limitaciones y el trabajo futuro.

### 2. La analogía
Es como **entregar un departamento**: limpiarlo, dejar el manual de los electrodomésticos (README) y ensayar qué le vas a decir al nuevo dueño (guion).

### 3. Cómo explicarlo en 1 minuto
> "En el último sprint dejamos el proyecto listo para que cualquiera lo instale con cuatro comandos del README: clonar, crear la base con la migración y ejecutar. Preparamos el guion de la demo con el orden de las pantallas y qué dice cada uno, y una lista de preguntas probables. La bitácora tiene todo: alcance, modelo de datos, cada sprint con sus pruebas y errores, y las limitaciones honestas, como que el tipo de cambio depende de APIs públicas o que el chat se actualiza cada 5 segundos."

### 4. Qué mostrar en vivo
1. Abrir **README.md** en GitHub (se ve formateado).
2. Abrir **docs/GUION_PRESENTACION.md** y mostrar la tabla del guion.

### 5. Palabras clave
- **README** = el archivo de "léeme" que explica qué es el proyecto y cómo correrlo.
- **Limitaciones** = lo que el sistema no hace o hace de forma simple, dicho con honestidad.
- **Trabajo futuro** = mejoras que dejamos planteadas para una siguiente versión.

### 6. Preguntas probables de la ingeniera
**P1: ¿Cómo lo instalo en mi computadora?**
R: Con el README: instalar .NET 10 y la herramienta `dotnet-ef`, clonar el repositorio, `dotnet ef database update` y `dotnet run`. El sistema crea solo los usuarios demo.

**P2: ¿Qué le falta al sistema?**
R: Está en el anexo D de la bitácora: otros países, notificaciones por correo, chat con WebSockets, asignar estudiantes a un asesor concreto y guardar archivos en la nube.

**P3: ¿Por qué documentaron tanto?**
R: Porque así cualquiera del equipo (o la ingeniera) puede entender cada decisión y repetir cada prueba. La bitácora también nos sirvió para no perder el hilo entre computadoras.


---

## Migración a la nube — la base de datos y los PDF en Supabase

### 1. Qué construimos
Pasamos la base de datos de la PC (LocalDB) a la **nube**, a un PostgreSQL gratis en **Supabase**, y los documentos que suben los estudiantes ahora se guardan en **Supabase Storage**. El sistema funciona igual, pero todos usan los mismos datos desde cualquier computadora.

### 2. La analogía
Antes cada uno tenía su **cuaderno** en la mochila (la base en su PC): si Franz anotaba algo, Stif no lo veía. Ahora usamos una **pizarra compartida en internet**: todos escriben y leen la misma. Los PDF están en un **casillero con llave** (bucket privado): solo nuestra app tiene la llave y decide a quién mostrarle cada archivo.

### 3. Cómo explicarlo en 1 minuto
> "Al principio la base estaba en LocalDB, que vive dentro de cada computadora, y teníamos que recrearla en cada PC. La pasamos a Supabase, que es PostgreSQL en la nube con un plan gratis sin tarjeta. Pensamos en Firebase, pero su base es NoSQL —guarda documentos sueltos, no tablas con relaciones— y para guardar archivos pide tarjeta. Como nuestro sistema es relacional, con Supabase solo cambiamos el 'traductor' de Entity Framework, de SQL Server a PostgreSQL, y regeneramos la migración. Los PDF se suben a un bucket privado con la API de Supabase. Y como el repositorio es público, las contraseñas no están en el código: cada uno las guarda en su PC con user-secrets."

### 4. Qué mostrar en vivo
1. Supabase → **Table Editor** → tabla `Users`: los mismos usuarios que se ven en la app.
2. En la app, como estudiante, subir un PDF → en Supabase → **Storage → documentos** aparece una carpeta con el número del usuario y el archivo con un nombre aleatorio.
3. Mostrar `appsettings.json`: la cadena de conexión está **vacía** (los secretos no van a GitHub).

### 5. Palabras clave
- **Nube** = servidores en internet que guardan los datos; no dependen de tu PC.
- **PostgreSQL** = una base de datos relacional gratis, parecida a SQL Server.
- **Supabase** = un servicio que te da PostgreSQL y almacenamiento de archivos en la nube.
- **Bucket** = una "carpeta" de archivos en la nube; el nuestro es privado.
- **Proveedor de EF Core** = la pieza que traduce LINQ al SQL de cada motor (SQL Server, PostgreSQL…).
- **User-secrets** = una libreta privada de .NET en tu PC para guardar contraseñas fuera del proyecto.

### 6. Preguntas probables de la ingeniera
**P1: ¿Por qué Supabase y no Firebase?**
R: Porque nuestro sistema es relacional (usuarios, perfiles, requisitos, presupuestos con claves foráneas). Firebase usa una base NoSQL y nos obligaba a reescribir todo; además, su almacenamiento de archivos pide tarjeta. Supabase es PostgreSQL, gratis y sin tarjeta, y Entity Framework funciona igual.

**P2: ¿Cualquiera puede ver los PDF o los datos si conoce la dirección de Supabase?**
R: No. El bucket es privado y quitamos todos los permisos a los usuarios anónimos de Supabase en la migración. Solo nuestra app entra, con una llave secreta que está en el servidor y nunca llega al navegador.

**P3: ¿Qué pasa si no hay internet en la presentación?**
R: La app no podría leer la base, porque está en la nube. Por eso llevamos internet del celular como respaldo. Es el precio de compartir los datos entre todos; a cambio, ya no hay que recrear la base en cada PC.


---

## Mejora — Entrar como en Teams: correo, y luego huella o contraseña

### 1. Qué construimos
El inicio de sesión ahora tiene dos pasos, como Teams: primero escribes tu **correo** y luego eliges **poner tu huella** (en la PC o escaneando un QR con tu celular) o **escribir tu contraseña**.

### 2. La analogía
Es como entrar a un edificio con recepción: primero dices tu nombre (el correo). Si ya tienes tu **tarjeta con huella** registrada, la recepcionista te dice "pon tu dedo aquí". Si no la tienes o la olvidaste, te pide tu **clave** de siempre.

### 3. Cómo explicarlo en 1 minuto
> "Copiamos la forma en que entra Microsoft Teams. Escribes tu correo y el sistema revisa si tienes una huella registrada. Si la tienes, se abre la ventana para poner el dedo; si tu computadora no tiene lector, eliges 'usar un teléfono', aparece un código QR, lo escaneas con el celular y pones la huella en el celular. Y si no quieres, das clic en 'usar mi contraseña'. La llave del celular se guarda en tu cuenta de Google o de Apple, por eso funciona igual la próxima vez. Para no ayudar a los atacantes, un correo que no existe se ve igual que una cuenta sin huella."

### 4. Qué mostrar en vivo
1. **Iniciar sesión** → escribir el correo → *Siguiente* → se ve el correo arriba con *Cambiar*.
2. **Seguridad** → **📱 Con mi celular (QR)** → escanear con el celular → huella.
3. Cerrar sesión → correo → se abre la huella sola → entrar. Mostrar también *"Usar mi contraseña en su lugar"*.

### 5. Palabras clave
- **Login en dos pasos** = primero el correo y después cómo demuestras que eres tú.
- **Passkey / llave de acceso** = la "llave" que guarda tu celular o PC y se abre con tu huella.
- **QR (transporte híbrido)** = el código que une la PC con tu celular por un momento, para usar la huella del celular.
- **Enumeración de usuarios** = cuando un sistema deja adivinar qué correos existen; lo evitamos.

### 6. Preguntas probables de la ingeniera
**P1: ¿El QR manda mi huella a la computadora?**
R: No. El celular comprueba tu huella y solo envía una firma digital. La huella nunca sale del teléfono.

**P2: ¿Y si pierdo el celular?**
R: Entras con tu contraseña ("Usar mi contraseña en su lugar") y en *Seguridad* quitas ese dispositivo y registras otro.

**P (extra): ¿Por qué en nuestra PC el QR se quedaba colgado?**
R: Porque esa PC no tiene Bluetooth. El estándar usa Bluetooth para comprobar que el celular está **cerca** de la computadora; así nadie puede usar tu huella desde otra ciudad. Ahora la app lo detecta y lo avisa. Para usar la huella del celular, abrimos la app directamente en el celular con un túnel https.

**P3: ¿Por qué pedir primero el correo y no todo junto?**
R: Porque así el sistema sabe si tienes huella y te la ofrece primero, como Teams o Google. Si no la tienes, te pide la contraseña. Para quien no tiene huella son los mismos datos, y se gana comodidad para quien sí la tiene.

---

## Si algo falla antes de la presentación

> **Nota (3-dic):** desde la migración a Supabase el proyecto ya no usa LocalDB; este problema solo aplica a versiones anteriores. Si ahora la app no abre, revisa el internet, que el proyecto de Supabase no esté pausado y que tengas los `user-secrets` (README).

**Síntoma:** al pulsar la flecha verde en Visual Studio sale *"Error occurred during LocalDB instance startup"* o la página no abre.

**En simple:** LocalDB es un "mini SQL Server" que se enciende solo cuando la app lo necesita. A veces no logra encenderse. Es como un motor que no arranca a la primera.

**Qué hacer, en orden:**
1. Abrir PowerShell y ejecutar `sqllocaldb stop MSSQLLocalDB` y después `sqllocaldb start MSSQLLocalDB`.
2. En Visual Studio usar **Depurar → Iniciar sin depurar (Ctrl+F5)**.
3. Cerrar Visual Studio del todo, volver a abrir `RutaEuropa.slnx` y ejecutar.
4. Plan B para la demo: en una terminal, `dotnet run --project RutaEuropa --launch-profile http` y abrir `http://localhost:5073`.

**Si la ingeniera pregunta qué pasó:** "LocalDB es un SQL Server pequeño que se enciende solo, *dentro* del primer programa que lo usa. Lo habíamos encendido desde otra herramienta (la terminal de pruebas) y Visual Studio no podía usar esa instancia ni encender otra. En el Visor de eventos de Windows vimos el error 575. Al cerrar y reabrir Visual Studio, LocalDB arrancó desde la app y todo funcionó. La app y la base de datos estaban bien: el problema era del entorno."
