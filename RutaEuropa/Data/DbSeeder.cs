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

        private const string Example = "EJEMPLO – SIN VERIFICAR: ";

        // Contraseñas SOLO DE DESARROLLO (se guardan hasheadas, nunca en texto plano).
        private const string AdminEmail = "admin@rutaeuropa.test";
        private const string AdminPassword = "Admin123!";
        private const string StudentEmail = "estudiante@rutaeuropa.test";
        private const string StudentPassword = "Estudiante123!";
        // Segunda estudiante demo con OTRO perfil (menor de edad y con rechazo de visa previo),
        // para mostrar en la presentación que el checklist cambia según el perfil.
        private const string Student2Email = "estudiante2@rutaeuropa.test";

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
                        Phone = "+591 70000002",
                        // Fecha relativa a HOY: siempre tendrá 16 años, aunque la demo sea otro año.
                        BirthDate = DateTime.Today.AddYears(-16),
                        CityOfResidence = "Santa Cruz",
                        Occupation = "Estudiante de colegio",
                        DesiredStartDate = DateTime.Today.AddMonths(6),
                        CourseWeeks = 12,
                        PreferredCourseId = intensive?.CourseId,
                        HasPreviousVisaRefusal = true,
                        PlansToWork = false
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
            foreach (var roleName in new[] { RoleAdmin, RoleStudent })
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
                new Requirement { Title = "Autorización de viaje para menores", Stage = RequirementStage.PreTravel, SortOrder = 5, Condition = RequirementCondition.OnlyMinors, Description = Example + "permiso de los padres o tutores para el viaje del menor." },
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
