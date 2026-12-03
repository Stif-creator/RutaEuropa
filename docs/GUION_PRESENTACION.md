# Ruta Europa — Guion de presentación

**Duración objetivo:** 8 a 10 minutos de demo + preguntas · **Equipo:** Stif Lazo Barreto · Franz Villaroel Jattaco

---

## 0. Antes de empezar (5 minutos antes)
1. Abrir `RutaEuropa.slnx` en Visual Studio y pulsar ▶ (perfil `http`). Necesita **internet** (la base está en Supabase). Antes, entrar a supabase.com y comprobar que el proyecto `ruta-europa` no esté pausado (el plan gratis lo pausa tras 7 días sin uso).
2. Tener abiertas **dos ventanas** del navegador: una normal y una de **incógnito** (para mostrar dos usuarios a la vez).
3. Tener a mano un **PDF cualquiera** (será "el pasaporte").
4. Si la PC tiene **Windows Hello** (huella, rostro o PIN) o un celular cerca: registrar antes la huella del Admin en **Seguridad**, para la demo biométrica.
5. Comprobar internet (para el tipo de cambio en tiempo real). Si no hay, el sistema muestra el valor de respaldo: decirlo con naturalidad.

---

## 1. Guion de la demo (orden de pantallas y qué decir)

| Min | Quién | Pantalla | Qué hacer | Qué decir (idea) |
|---|---|---|---|---|
| 0:00 | **Stif** | Portada | Mostrar la portada y el aviso legal del pie | "Ruta Europa ayuda a bolivianos que quieren estudiar inglés en Irlanda: cuánto cuesta, qué papeles preparar y en qué orden. Es informativa: no garantiza visas." |
| 0:45 | **Stif** | Registro | Intentar registrar a alguien con 16 años → error | "Solo mayores de 18. Las contraseñas se guardan con **hash**, nunca en texto." |
| 1:30 | **Stif** | Login como `estudiante@…` → Perfil | Abrir "Editar perfil": prefijo con banderas, fecha de inicio, semanas | "Elegimos el país con su bandera; si planea trabajar con pocas semanas, el sistema le **avisa**." |
| 2:30 | **Franz** | Calculadora | Calcular 25 semanas | "Separamos **lo que pagarás** de **lo que debes demostrar**: nunca se suman. El equivalente en bolivianos usa el **dólar paralelo en tiempo real** (Binance P2P), porque nadie cambia al oficial de 6,96." |
| 3:30 | **Franz** | Plan de viaje y documentos | Subir el PDF en "Pasaporte vigente" → "En revisión" | "Cada requisito se cumple **subiendo el documento**; queda en revisión hasta que el asesor lo apruebe." |
| 4:15 | **Franz** | Chat con mi asesor | Mostrar el grupo (3 asesores, quién está en turno) y escribir una pregunta | "Es un **chat grupal**: lo ven todos los asesores en turno y cualquiera puede responder." |
| 5:00 | **Franz** | (incógnito) Login `asesor2@…` | Panel del asesor → aviso en la campanita → responder el chat | "El asesor recibe el aviso porque está en turno. Al responder, se ve **quién** respondió." Volver a la ventana del estudiante: la respuesta aparece **sola**. |
| 6:00 | **Franz** | Revisar documentos | El sistema pide verificación → confirmar → **Rechazar** con mensaje | "Revisar documentos es crítico: pide la **huella** (o la contraseña si aún no registró una). Luego tiene 30 minutos." |
| 6:45 | **Stif** | (normal) Plan de viaje | Ver el rechazo con el mensaje y el aviso en la campanita | "El estudiante sabe exactamente qué corregir." |
| 7:15 | **Stif** | Login con huella como Admin | Botón **"Entrar con huella"** (si se preparó) | "La huella **nunca sale del dispositivo**: el servidor guarda solo una llave pública y comprueba una firma (WebAuthn, el estándar de los bancos)." |
| 8:00 | **Stif** | Panel general → Auditoría | Mostrar actividad reciente, filtrar por "Documentos", exportar CSV | "El Admin no lee chats ni documentos: supervisa con números y con la **auditoría** (quién hizo qué y cuándo)." |
| 8:45 | **Stif** | Configuración / Cursos | Mostrar el tipo de cambio en vivo y un curso "⚠ Sin verificar" | "Los datos de ejemplo están marcados sin verificar; el Admin carga los reales con su **fuente oficial y fecha**." |
| 9:30 | **Ambos** | — | Cierre | "Hicimos 8 sprints con bitácora, 4 bloques de mejoras del equipo y más de 80 pruebas automáticas." |

---

## 2. Preguntas probables del docente (respuesta corta)

1. **¿Por qué una base de datos relacional?**
   Porque los datos están muy conectados (usuario → perfil → documentos → requisito → fuente oficial) y necesitamos integridad: claves foráneas, email único y montos exactos `decimal(18,2)`. Además es lo que vimos en clase.

1b. **¿Dónde está la base de datos?**
   En la nube, en **Supabase**: un PostgreSQL gratis. Elegimos Supabase y no Firebase porque Firebase guarda documentos (NoSQL) y su almacenamiento de archivos pide tarjeta; nuestro sistema es relacional y con Supabase solo cambiamos el proveedor de EF Core. Los PDF están en Supabase Storage, en un bucket privado. Las claves no están en GitHub: cada uno las guarda con `dotnet user-secrets`.
2. **¿Qué es una migración?**
   Un archivo que describe un cambio en la estructura de la base (crear una tabla, agregar una columna). Con `dotnet ef database update` se aplican en orden; así cualquiera recrea la base igual. Al pasar a Supabase (PostgreSQL) regeneramos las migraciones: hoy hay una, `InitialCreatePostgres`, que crea las 18 tablas.

3. **¿Cómo funciona la autenticación por cookies?**
   Al iniciar sesión, el servidor comprueba el hash de la contraseña y entrega una **cookie cifrada** con *claims* (id, nombre, correo, rol). En cada página el navegador la envía y `[Authorize(Roles = …)]` decide si puede entrar.

4. **¿Por qué guardan la contraseña con hash?**
   Porque un hash no se puede revertir: si alguien roba la base, no obtiene las contraseñas. Usamos `PasswordHasher`, que además agrega "sal" aleatoria.

5. **¿Cómo funciona la huella? ¿Guardan la huella?**
   No. Usamos **WebAuthn**: el dispositivo guarda una llave privada que solo se abre con la huella, y el servidor guarda la **llave pública**. Al entrar, el servidor envía un desafío de un solo uso, el dispositivo lo firma y nosotros verificamos la firma. Probamos además ataques: firma alterada, repetida, de otro sitio, contador que retrocede… todos se rechazan.

6. **¿Por qué se desactiva en vez de borrar?**
   Porque un curso o requisito en uso está referenciado por presupuestos, perfiles o documentos; borrarlo rompería esos datos. Al desactivarlo deja de ofrecerse, pero el historial queda intacto.

7. **¿Cómo separan pagos y fondos?**
   Cada costo tiene un tipo (`Payment` o `ProofOfFunds`). El servicio `BudgetCalculator` los suma en **dos totales distintos** y la vista los muestra en dos bloques; nunca existe un "total general".

8. **¿Cómo se personalizan los requisitos?**
   `RequirementEngine` filtra los requisitos activos según el perfil: siempre, solo si tuvo un rechazo de visa, o solo si planea trabajar. Por eso Lucía ve requisitos que el estudiante demo no ve.

9. **¿De dónde sale el tipo de cambio? ¿Es oficial?**
   Es el **dólar paralelo** de Binance P2P (vía CriptoYa) multiplicado por el EUR/USD del Banco Central Europeo, con caché de 10 minutos y respaldo manual si no hay internet. Es una referencia, no un dato oficial, y así lo decimos en pantalla.

10. **¿Cómo evitan que un usuario vea datos de otro?**
    El id del usuario sale **siempre de la cookie**, nunca de la URL. Si alguien cambia el número en la dirección, recibe 404 (lo probamos en presupuestos, documentos y chat). Además todos los formularios tienen token **antiforgery**.

11. *(Extra)* **¿Por qué el chat se actualiza cada 5 segundos y no "en vivo de verdad"?**
    Para no usar librerías JavaScript externas (SignalR): la página pregunta al servidor solo por los mensajes nuevos. Es simple, se explica en 5 líneas y basta para este uso.

---

## 3. Reparto de quién explica qué (según el cronograma)

| Tema | Responsable | Por qué |
|---|---|---|
| Alcance, base de datos y modelo (ER, migraciones, Fluent API) | **Stif** | Sprints 0–1 (diseño de BD y modelos) |
| Autenticación, roles, hash, **biometría** y auditoría | **Stif** | Sprint 2 (configuración y autenticación) + bloque 4 |
| Perfil y personalización (prefijo, +18, semanas) | **Stif** | Sprint 3 (perfil) + bloque 1 |
| Panel administrativo, CRUD y desactivación | **Stif** | Sprint 4 |
| Lógica de requisitos y fuentes oficiales | **Stif** | Sprint 5 (parte A) |
| Prototipos, layout, navegación y dashboard | **Franz** | Sprints 1–2 (interfaces y layout) |
| Calculadora y **tipo de cambio en tiempo real** | **Franz** | Sprint 3 (calculadora) |
| Plan de viaje y documentos (subida y revisión) | **Franz** | Sprint 5 (checklist y documentos) + bloque 2 |
| Chat grupal de asesores y avisos | **Franz** | Integración (Sprint 6) + bloque 3 |
| Pruebas funcionales y cierre | **Ambos** | Sprints 7–8 |

**Consejo:** cada uno debe poder explicar también la parte del otro en una frase (por si el docente pregunta "al azar"). Repasen juntos `docs/EXPLICACION_PARA_CLASE.md`.
