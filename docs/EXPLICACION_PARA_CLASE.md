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

## Si algo falla antes de la presentación

**Síntoma:** al pulsar la flecha verde en Visual Studio sale *"Error occurred during LocalDB instance startup"* o la página no abre.

**En simple:** LocalDB es un "mini SQL Server" que se enciende solo cuando la app lo necesita. A veces no logra encenderse. Es como un motor que no arranca a la primera.

**Qué hacer, en orden:**
1. Abrir PowerShell y ejecutar `sqllocaldb stop MSSQLLocalDB` y después `sqllocaldb start MSSQLLocalDB`.
2. En Visual Studio usar **Depurar → Iniciar sin depurar (Ctrl+F5)**.
3. Cerrar Visual Studio del todo, volver a abrir `RutaEuropa.slnx` y ejecutar.
4. Plan B para la demo: en una terminal, `dotnet run --project RutaEuropa --launch-profile http` y abrir `http://localhost:5073`.

**Si la ingeniera pregunta qué pasó:** "LocalDB es un SQL Server pequeño que se enciende solo, *dentro* del primer programa que lo usa. Lo habíamos encendido desde otra herramienta (la terminal de pruebas) y Visual Studio no podía usar esa instancia ni encender otra. En el Visor de eventos de Windows vimos el error 575. Al cerrar y reabrir Visual Studio, LocalDB arrancó desde la app y todo funcionó. La app y la base de datos estaban bien: el problema era del entorno."
