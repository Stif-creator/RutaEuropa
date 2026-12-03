using Microsoft.EntityFrameworkCore;
using RutaEuropa.Models;

namespace RutaEuropa.Data
{
    // Puente entre las clases C# y la base de datos (igual que StoreDbContext en clase).
    // Cada DbSet se convierte en una tabla.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Rol> Rols { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<OfficialSource> OfficialSources { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<AgencyService> AgencyServices { get; set; }
        public DbSet<CostItem> CostItems { get; set; }
        public DbSet<Requirement> Requirements { get; set; }
        public DbSet<UserRequirementProgress> UserRequirementProgress { get; set; }
        public DbSet<UserDocument> UserDocuments { get; set; }
        public DbSet<BudgetEstimate> BudgetEstimates { get; set; }
        public DbSet<BudgetEstimateLine> BudgetEstimateLines { get; set; }
        public DbSet<AdvisorRequest> AdvisorRequests { get; set; }
        public DbSet<AppSetting> AppSettings { get; set; }
        public DbSet<AdvisorMessage> AdvisorMessages { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<UserCredential> UserCredentials { get; set; }

        // Fluent API: reglas que no se pueden (o no conviene) expresar con Data Annotations.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Montos: decimal(18,2) en todas las columnas de dinero ----------
            modelBuilder.Entity<Course>().Property(c => c.WeeklyPriceEur).HasPrecision(18, 2);
            modelBuilder.Entity<AgencyService>().Property(s => s.PriceEur).HasPrecision(18, 2);
            modelBuilder.Entity<CostItem>().Property(c => c.AmountEur).HasPrecision(18, 2);
            modelBuilder.Entity<BudgetEstimate>().Property(b => b.TotalPaymentsEur).HasPrecision(18, 2);
            modelBuilder.Entity<BudgetEstimate>().Property(b => b.TotalFundsEur).HasPrecision(18, 2);
            modelBuilder.Entity<BudgetEstimateLine>().Property(l => l.AmountEur).HasPrecision(18, 2);

            // ---------- Usuarios y roles ----------
            // Email único: no puede haber dos cuentas con el mismo correo.
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<Rol>().HasIndex(r => r.RolName).IsUnique();

            modelBuilder.Entity<User>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.Restrict); // no se puede borrar un rol con usuarios

            // 1–1 User ↔ StudentProfile (PK compartida). Si se borra el usuario, se borra su perfil.
            modelBuilder.Entity<StudentProfile>()
                .HasOne(p => p.User)
                .WithOne(u => u.StudentProfile)
                .HasForeignKey<StudentProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentProfile>()
                .HasOne(p => p.PreferredCourse)
                .WithMany()
                .HasForeignKey(p => p.PreferredCourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Catálogo → fuente oficial (Restrict) ----------
            modelBuilder.Entity<Course>()
                .HasOne(c => c.OfficialSource)
                .WithMany(s => s.Courses)
                .HasForeignKey(c => c.OfficialSourceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CostItem>()
                .HasOne(c => c.OfficialSource)
                .WithMany(s => s.CostItems)
                .HasForeignKey(c => c.OfficialSourceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Requirement>()
                .HasOne(r => r.OfficialSource)
                .WithMany(s => s.Requirements)
                .HasForeignKey(r => r.OfficialSourceId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Progreso del checklist: clave compuesta ----------
            modelBuilder.Entity<UserRequirementProgress>()
                .HasKey(p => new { p.UserId, p.RequirementId });

            modelBuilder.Entity<UserRequirementProgress>()
                .HasOne(p => p.User)
                .WithMany(u => u.RequirementProgress)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRequirementProgress>()
                .HasOne(p => p.Requirement)
                .WithMany()
                .HasForeignKey(p => p.RequirementId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Documentos del usuario ----------
            modelBuilder.Entity<UserDocument>()
                .HasOne(d => d.User)
                .WithMany(u => u.Documents)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserDocument>()
                .HasOne(d => d.Requirement)
                .WithMany()
                .HasForeignKey(d => d.RequirementId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Presupuestos ----------
            modelBuilder.Entity<BudgetEstimate>()
                .HasOne(b => b.User)
                .WithMany(u => u.BudgetEstimates)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BudgetEstimate>()
                .HasOne(b => b.Course)
                .WithMany()
                .HasForeignKey(b => b.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Las líneas son parte del presupuesto: si se borra el presupuesto, se borran sus líneas.
            modelBuilder.Entity<BudgetEstimateLine>()
                .HasOne(l => l.BudgetEstimate)
                .WithMany(b => b.Lines)
                .HasForeignKey(l => l.BudgetEstimateId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- Solicitudes al asesor ----------
            // Si se borrara el usuario, la solicitud se conserva (UserId queda en NULL).
            modelBuilder.Entity<AdvisorRequest>()
                .HasOne(a => a.User)
                .WithMany(u => u.AdvisorRequests)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ---------- Chat con el asesor (bloque 3) ----------
            // La conversación es del estudiante: si se borrara el estudiante, se borran sus mensajes.
            modelBuilder.Entity<AdvisorMessage>()
                .HasOne(m => m.Student)
                .WithMany()
                .HasForeignKey(m => m.StudentUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // El remitente también es un User. SQL Server no permite DOS caminos en cascada hacia
            // la misma tabla, así que este se deja en NoAction (los usuarios nunca se borran: se desactivan).
            modelBuilder.Entity<AdvisorMessage>()
                .HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // Para cargar rápido la conversación de un estudiante en orden.
            modelBuilder.Entity<AdvisorMessage>().HasIndex(m => new { m.StudentUserId, m.AdvisorMessageId });

            // ---------- Notificaciones (bloque 3) ----------
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Notification>().HasIndex(n => new { n.UserId, n.IsRead });

            // ---------- Auditoría (bloque 4) ----------
            // Sin FK a Users a propósito (el registro no debe cambiar ni borrarse). Índice por fecha para listar lo más reciente.
            modelBuilder.Entity<AuditLog>().HasIndex(a => a.CreatedAt);

            // ---------- Llaves biométricas / passkeys (WebAuthn) ----------
            // Si se borrara el usuario, se borran sus llaves. El CredentialId es único: una llave = un dueño.
            modelBuilder.Entity<UserCredential>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<UserCredential>().HasIndex(c => c.CredentialId).IsUnique();
        }
    }
}
