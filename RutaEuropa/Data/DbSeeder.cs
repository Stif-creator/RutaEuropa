using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Models;
using RutaEuropa.Models.Enums;

namespace RutaEuropa.Data
{
    // Carga datos iniciales al arrancar la aplicación.
    // Es IDEMPOTENTE: antes de insertar cada grupo revisa si ya existe,
    // así puede ejecutarse muchas veces sin duplicar nada.
    //
    // IMPORTANTE: todos los montos y requisitos son EJEMPLOS SIN VERIFICAR.
    // Los datos reales los carga el equipo desde el panel Admin con su fuente y fecha.
    public static class DbSeeder
    {
        public const string RoleAdmin = "Admin";
        public const string RoleStudent = "Student";
        // Bloque 4: el asesor es un rol propio. Atiende el chat, revisa documentos y solicitudes.
        // El Admin ya no hace ese trabajo: mantiene el catálogo, los usuarios y mira la auditoría.
        public const string RoleAdvisor = "Advisor";

        private const string Example = "EJEMPLO – SIN VERIFICAR: ";

        // Contraseñas SOLO DE DESARROLLO (se guardan hasheadas, nunca en texto plano).
        private const string AdminEmail = "admin@rutaeuropa.test";
        private const string AdminPassword = "Admin123!";
        private const string StudentEmail = "estudiante@rutaeuropa.test";
        private const string StudentPassword = "Estudiante123!";
        private const string AdvisorEmail = "asesor@rutaeuropa.test";
        private const string AdvisorPassword = "Asesor123!";
        // Segunda estudiante demo con OTRO perfil (rechazo de visa previo y planea trabajar con pocas semanas),
        // para mostrar en la presentación que el checklist y los avisos cambian según el perfil.
        // (Antes era menor de edad; desde la corrección "solo mayores de 18" es adulta.)
        private const string Student2Email = "estudiante2@rutaeuropa.test";
        private const int Student2Age = 22;

        public static async Task SeedAsync(AppDbContext context)
        {
            await SeedRolesAsync(context);
            await SeedUsersAsync(context);
            await SeedOfficialSourcesAsync(context);
            await SeedCoursesAsync(context);
            await SeedAgencyServicesAsync(context);
            await SeedCostItemsAsync(context);
            await SeedRequirementsAsync(context);
            await SeedDemoDataAsync(context);
            await ApplyPolicyUpdatesAsync(context);
            await SeedChatDemoAsync(context);
        }

        // Conversación de EJEMPLO en el chat (bloque 3), para mostrarla en la presentación.
        // Solo se crea si todavía no existe ningún mensaje en el sistema.
        private static async Task SeedChatDemoAsync(AppDbContext context)
        {
            if (await context.AdvisorMessages.AnyAsync()) return;

            var student = await context.Users.FirstOrDefaultAsync(u => u.Email == StudentEmail);
            var admin = await context.Users.FirstOrDefaultAsync(u => u.Email == AdvisorEmail); // la asesora responde
            if (student == null || admin == null) return;

            DateTime start = DateTime.Now.AddHours(-2);
            context.AdvisorMessages.AddRange(
                new AdvisorMessage
                {
                    StudentUserId = student.UserId, SenderUserId = student.UserId, IsFromAdvisor = false,
                    Body = "EJEMPLO: Hola, ¿qué documento conviene preparar primero?",
                    SentAt = start, ReadAt = start.AddMinutes(10)
                },
                new AdvisorMessage
                {
                    StudentUserId = student.UserId, SenderUserId = admin.UserId, IsFromAdvisor = true,
                    Body = "EJEMPLO: ¡Hola! Empieza por el pasaporte vigente: súbelo en \"Plan de viaje y documentos\" y lo revisamos.",
                    SentAt = start.AddMinutes(12)
                });
            context.Notifications.Add(new Notification
            {
                UserId = student.UserId,
                Message = "Tu asesor te respondió en el chat.",
                Url = "/Chat",
                Kind = RutaEuropa.Services.Notifier.KindMessage,
                CreatedAt = start.AddMinutes(12)
            });
            await context.SaveChangesAsync();
        }

        // Ajustes de las correcciones del equipo (30-nov) que también deben llegar a las BD
        // que ya existían. Todo es idempotente: si ya está aplicado, no cambia nada.
        private static async Task ApplyPolicyUpdatesAsync(AppDbContext context)
        {
            // 1) Solo mayores de 18: el requisito para menores ya no aplica a nadie → se desactiva (no se borra).
            var minorRequirements = await context.Requirements
                .Where(r => r.Condition == RequirementCondition.OnlyMinors && r.IsActive)
                .ToListAsync();
            foreach (var r in minorRequirements) r.IsActive = false;

            // 2) La estudiante demo Lucía pasa a ser adulta y planea trabajar (para mostrar el aviso de semanas).
            var lucia = await context.StudentProfiles
                .FirstOrDefaultAsync(p => p.User!.Email == Student2Email);
            if (lucia != null && lucia.BirthDate > DateTime.Today.AddYears(-18))
            {
                lucia.BirthDate = DateTime.Today.AddYears(-Student2Age);
                lucia.Occupation = "Estudiante universitaria";
                lucia.PlansToWork = true;
            }

            // 3) Teléfonos antiguos "+591 7000..." → prefijo y número por separado.
            var oldPhones = await context.StudentProfiles
                .Where(p => p.PhonePrefix == null && p.Phone != null && p.Phone.StartsWith("+"))
                .ToListAsync();
            foreach (var p in oldPhones)
            {
                var (prefix, number) = RutaEuropa.Services.PhoneCountries.Split(p.Phone);
                p.PhonePrefix = prefix;
                p.Phone = number;
            }

            // 4) Semanas mínimas para trabajar: valor de EJEMPLO – SIN VERIFICAR (el Admin lo confirma en Configuración).
            if (!await context.AppSettings.AnyAsync(s => s.Key == RutaEuropa.Services.WorkPermissionRule.Key))
            {
                context.AppSettings.Add(new AppSetting
                {
                    Key = RutaEuropa.Services.WorkPermissionRule.Key,
                    Value = RutaEuropa.Services.WorkPermissionRule.DefaultMinWeeks.ToString(),
                    UpdatedAt = DateTime.Now
                });
            }

            // 5) Bloque 4: los mensajes de asesor que respondió el Admin (antes de existir el rol) pasan a la asesora demo.
            var advisorUser = await context.Users.FirstOrDefaultAsync(u => u.Email == AdvisorEmail);
            var adminUser = await context.Users.FirstOrDefaultAsync(u => u.Email == AdminEmail);
            if (advisorUser != null && adminUser != null)
            {
                await context.AdvisorMessages
                    .Where(m => m.IsFromAdvisor && m.SenderUserId == adminUser.UserId)
                    .ExecuteUpdateAsync(x => x.SetProperty(m => m.SenderUserId, advisorUser.UserId));
            }

            await context.SaveChangesAsync();
        }

        // Datos para la DEMOSTRACIÓN (Sprint 6). Va al final porque usa cursos ya sembrados.
        private static async Task SeedDemoDataAsync(AppDbContext context)
        {
            var hasher = new PasswordHasher<User>();
            int studentRolId = (await context.Rols.FirstAsync(r => r.RolName == RoleStudent)).RolId;

            if (!await context.Users.AnyAsync(u => u.Email == Student2Email))
            {
                var intensive = await context.Courses.FirstOrDefaultAsync(c => c.Name == "Inglés Intensivo");
                var student2 = new User
                {
                    FullName = "Lucía Demo",
                    Email = Student2Email,
                    RolId = studentRolId,
                    StudentProfile = new StudentProfile
                    {
                        PhonePrefix = "+591",
                        Phone = "70000002",
                        // Fecha relativa a HOY: siempre tendrá 22 años, aunque la demo sea otro año.
                        BirthDate = DateTime.Today.AddYears(-Student2Age),
                        CityOfResidence = "Santa Cruz",
                        Occupation = "Estudiante universitaria",
                        DesiredStartDate = DateTime.Today.AddMonths(6),
                        CourseWeeks = 12,
                        PreferredCourseId = intensive?.CourseId,
                        HasPreviousVisaRefusal = true,
                        PlansToWork = true   // con 12 semanas: muestra el aviso de permiso de trabajo
                    }
                };
                student2.PasswordHash = hasher.HashPassword(student2, StudentPassword);
                context.Users.Add(student2);
                await context.SaveChangesAsync();
            }

            // Una solicitud de ejemplo del estudiante demo, para que el Admin vea cómo se atienden.
            var student = await context.Users.FirstOrDefaultAsync(u => u.Email == StudentEmail);
            if (student != null && !await context.AdvisorRequests.AnyAsync(a => a.UserId == student.UserId))
            {
                context.AdvisorRequests.Add(new AdvisorRequest
                {
                    UserId = student.UserId,
                    FullName = student.FullName,
                    Email = student.Email,
                    Message = "EJEMPLO: Hola, quisiera saber si puedo empezar el curso en marzo y qué documentos debo preparar primero.",
                    Status = AdvisorRequestStatus.New,
                    CreatedAt = DateTime.Now
                });
                await context.SaveChangesAsync();
            }
        }

        private static async Task SeedRolesAsync(AppDbContext context)
        {
            foreach (var roleName in new[] { RoleAdmin, RoleStudent, RoleAdvisor })
            {
                if (!await context.Rols.AnyAsync(r => r.RolName == roleName))
                {
                    context.Rols.Add(new Rol { RolName = roleName });
                }
            }
            await context.SaveChangesAsync();
        }

        private static async Task SeedUsersAsync(AppDbContext context)
        {
            var hasher = new PasswordHasher<User>();
            int adminRolId = (await context.Rols.FirstAsync(r => r.RolName == RoleAdmin)).RolId;
            int studentRolId = (await context.Rols.FirstAsync(r => r.RolName == RoleStudent)).RolId;

            if (!await context.Users.AnyAsync(u => u.Email == AdminEmail))
            {
                var admin = new User
                {
                    FullName = "Administrador Ruta Europa",
                    Email = AdminEmail,
                    RolId = adminRolId
                };
                // HashPassword genera un hash con "sal" aleatoria: el mismo texto produce hashes distintos.
                admin.PasswordHash = hasher.HashPassword(admin, AdminPassword);
                context.Users.Add(admin);
            }

            // Equipo de 3 asesores demo con distinto turno (chat grupal). Misma contraseña de desarrollo.
            int advisorRolId = (await context.Rols.FirstAsync(r => r.RolName == RoleAdvisor)).RolId;
            var advisors = new[]
            {
                (Email: AdvisorEmail, Name: "Asesora Demo", OnDuty: true),               // turno mañana (en turno)
                (Email: "asesor2@rutaeuropa.test", Name: "Carlos Asesor Demo", OnDuty: true),   // turno tarde (en turno)
                (Email: "asesor3@rutaeuropa.test", Name: "Mariela Asesora Demo", OnDuty: false) // turno noche (fuera de turno)
            };
            foreach (var a in advisors)
            {
                if (await context.Users.AnyAsync(u => u.Email == a.Email)) continue;
                var advisor = new User { FullName = a.Name, Email = a.Email, RolId = advisorRolId, IsOnDuty = a.OnDuty };
                advisor.PasswordHash = hasher.HashPassword(advisor, AdvisorPassword);
                context.Users.Add(advisor);
            }

            if (!await context.Users.AnyAsync(u => u.Email == StudentEmail))
            {
                var student = new User
                {
                    FullName = "Estudiante Demo",
                    Email = StudentEmail,
                    RolId = studentRolId,
                    // Perfil 1–1 creado junto con el usuario (EF asigna el UserId automáticamente).
                    StudentProfile = new StudentProfile
                    {
                        CityOfResidence = "Cochabamba",
                        Occupation = "Estudiante universitario",
                        CourseWeeks = 25
                    }
                };
                student.PasswordHash = hasher.HashPassword(student, StudentPassword);
                context.Users.Add(student);
            }

            await context.SaveChangesAsync();
        }

        private static async Task SeedOfficialSourcesAsync(AppDbContext context)
        {
            if (await context.OfficialSources.AnyAsync()) return;

            // Solo dominios oficiales conocidos. NO se afirma que contengan ninguna cifra concreta.
            context.OfficialSources.AddRange(
                new OfficialSource { Name = "Irish Immigration Service (portal oficial)", Url = "https://www.irishimmigration.ie" },
                new OfficialSource { Name = "Gobierno de Irlanda (gov.ie)", Url = "https://www.gov.ie" }
            );
            await context.SaveChangesAsync();
        }

        private static async Task SeedCoursesAsync(AppDbContext context)
        {
            if (await context.Courses.AnyAsync()) return;

            context.Courses.AddRange(
                new Course
                {
                    Name = "Inglés General – Mañana",
                    SchoolName = "Escuela Ejemplo Dublín",
                    City = "Dublín",
                    WeeklyHours = 15,
                    WeeklyPriceEur = 200m,
                    Description = Example + "curso de inglés general en horario de mañana."
                },
                new Course
                {
                    Name = "Inglés General – Tarde",
                    SchoolName = "Escuela Ejemplo Dublín",
                    City = "Dublín",
                    WeeklyHours = 15,
                    WeeklyPriceEur = 170m,
                    Description = Example + "curso de inglés general en horario de tarde."
                },
                new Course
                {
                    Name = "Inglés Intensivo",
                    SchoolName = "Escuela Ejemplo Cork",
                    City = "Cork",
                    WeeklyHours = 20,
                    WeeklyPriceEur = 240m,
                    Description = Example + "curso intensivo con más horas por semana."
                }
            );
            await context.SaveChangesAsync();
        }

        private static async Task SeedAgencyServicesAsync(AppDbContext context)
        {
            if (await context.AgencyServices.AnyAsync()) return;

            context.AgencyServices.AddRange(
                new AgencyService { Name = "Asesoría personalizada del proceso", PriceEur = 150m, Description = Example + "acompañamiento de un asesor durante la preparación." },
                new AgencyService { Name = "Gestión de alojamiento inicial", PriceEur = 100m, Description = Example + "búsqueda y reserva del alojamiento de las primeras semanas." },
                new AgencyService { Name = "Recogida en el aeropuerto", PriceEur = 60m, Description = Example + "traslado desde el aeropuerto al alojamiento." }
            );
            await context.SaveChangesAsync();
        }

        private static async Task SeedCostItemsAsync(AppDbContext context)
        {
            if (await context.CostItems.AnyAsync()) return;

            context.CostItems.AddRange(
                // ----- PAGOS (lo que el estudiante paga) -----
                new CostItem { Name = "Matrícula de la escuela", AmountEur = 80m, CostType = CostType.Payment, IsMandatory = true, Description = Example + "pago único de inscripción en la escuela." },
                new CostItem { Name = "Seguro médico", AmountEur = 150m, CostType = CostType.Payment, IsMandatory = true, Description = Example + "seguro médico privado por la duración del curso." },
                new CostItem { Name = "Pasaje aéreo ida y vuelta", AmountEur = 1200m, CostType = CostType.Payment, IsMandatory = true, Description = Example + "estimación de pasaje Bolivia – Irlanda." },
                new CostItem { Name = "Tasa de registro migratorio", AmountEur = 300m, CostType = CostType.Payment, IsMandatory = true, Description = Example + "tasa del registro de residencia al llegar." },
                new CostItem { Name = "Alojamiento", AmountEur = 250m, CostType = CostType.Payment, IsPerWeek = true, IsMandatory = true, Description = Example + "costo semanal estimado de alojamiento." },
                new CostItem { Name = "Transporte local", AmountEur = 30m, CostType = CostType.Payment, IsPerWeek = true, IsMandatory = false, Description = Example + "costo semanal estimado de transporte público." },
                // ----- FONDOS A DEMOSTRAR (lo que se debe tener disponible, no se paga) -----
                new CostItem { Name = "Fondos de manutención", AmountEur = 4000m, CostType = CostType.ProofOfFunds, IsMandatory = true, Description = Example + "monto que el estudiante debe tener disponible para su manutención." },
                new CostItem { Name = "Fondos para imprevistos", AmountEur = 500m, CostType = CostType.ProofOfFunds, IsMandatory = false, Description = Example + "reserva recomendada para emergencias." }
            );
            await context.SaveChangesAsync();
        }

        private static async Task SeedRequirementsAsync(AppDbContext context)
        {
            if (await context.Requirements.AnyAsync()) return;

            context.Requirements.AddRange(
                // ----- ANTES DEL VIAJE -----
                new Requirement { Title = "Pasaporte vigente", Stage = RequirementStage.PreTravel, SortOrder = 1, Condition = RequirementCondition.Always, Description = Example + "pasaporte boliviano con vigencia suficiente para toda la estadía." },
                new Requirement { Title = "Carta de aceptación de la escuela", Stage = RequirementStage.PreTravel, SortOrder = 2, Condition = RequirementCondition.Always, Description = Example + "documento de la escuela que confirma la inscripción en el curso." },
                new Requirement { Title = "Seguro médico contratado", Stage = RequirementStage.PreTravel, SortOrder = 3, Condition = RequirementCondition.Always, Description = Example + "póliza de seguro médico que cubra el periodo del curso." },
                new Requirement { Title = "Evidencia de fondos", Stage = RequirementStage.PreTravel, SortOrder = 4, Condition = RequirementCondition.Always, Description = Example + "extractos bancarios que demuestren los fondos disponibles." },
                new Requirement { Title = "Autorización de viaje para menores", Stage = RequirementStage.PreTravel, SortOrder = 5, Condition = RequirementCondition.OnlyMinors, IsActive = false, Description = Example + "permiso de los padres o tutores para el viaje del menor." },
                new Requirement { Title = "Explicación del rechazo de visa previo", Stage = RequirementStage.PreTravel, SortOrder = 6, Condition = RequirementCondition.OnlyIfPreviousRefusal, Description = Example + "carta que explique las circunstancias de un rechazo anterior." },
                // ----- DESPUÉS DE LLEGAR -----
                new Requirement { Title = "Registro migratorio de residencia", Stage = RequirementStage.PostArrival, SortOrder = 1, Condition = RequirementCondition.Always, Description = Example + "registro ante la autoridad migratoria tras la llegada." },
                new Requirement { Title = "Comprobante de domicilio en Irlanda", Stage = RequirementStage.PostArrival, SortOrder = 2, Condition = RequirementCondition.Always, Description = Example + "documento que acredite la dirección de residencia." },
                new Requirement { Title = "Apertura de cuenta bancaria", Stage = RequirementStage.PostArrival, SortOrder = 3, Condition = RequirementCondition.Always, IsMandatory = false, Description = Example + "cuenta bancaria local para gastos diarios." },
                new Requirement { Title = "Número de identificación para trabajar", Stage = RequirementStage.PostArrival, SortOrder = 4, Condition = RequirementCondition.OnlyIfPlansToWork, Description = Example + "número personal necesario para trabajar legalmente." }
            );
            await context.SaveChangesAsync();
        }
    }
}
