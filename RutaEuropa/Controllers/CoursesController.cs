using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Filters;
using RutaEuropa.Models;
using RutaEuropa.Models.ViewModels;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // CRUD de cursos. Es el MODELO que siguen los demás controladores del catálogo:
    //   Index (listado con filtro) → Details → Create GET/POST → Edit GET/POST → Delete GET/POST.
    // [Authorize(Roles = "Admin")] en la clase protege TODAS las acciones a la vez.
    [Authorize(Roles = "Admin")]
    [RequireRecentVerification] // cambios críticos: huella en los últimos 30 minutos
    public class CoursesController : Controller
    {
        private readonly AppDbContext _context;

        // El DbContext llega por inyección de dependencias (registrado en Program.cs).
        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Courses?status=active|inactive|all
        public async Task<IActionResult> Index(string status = "active")
        {
            // IQueryable: la consulta se va armando y recién se ejecuta en ToListAsync().
            IQueryable<Course> query = _context.Courses
                .AsNoTracking()                 // solo lectura: EF no necesita vigilar cambios
                .Include(c => c.OfficialSource); // trae también la fuente (JOIN)

            if (status == "active") query = query.Where(c => c.IsActive);
            else if (status == "inactive") query = query.Where(c => !c.IsActive);

            ViewBag.Status = status;
            return View(await query.OrderBy(c => c.Name).ToListAsync());
        }

        // GET: /Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var course = await _context.Courses
                .AsNoTracking()
                .Include(c => c.OfficialSource)
                .FirstOrDefaultAsync(c => c.CourseId == id);
            if (course == null) return NotFound();

            ViewBag.UsageCount = await CountUsageAsync(course.CourseId);
            return View(course);
        }

        // GET: /Courses/Create
        public async Task<IActionResult> Create()
        {
            var model = new CourseFormViewModel { Course = new Course { IsActive = true } };
            model.Sources = await BuildSourcesAsync(null);
            return View(model);
        }

        // POST: /Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseFormViewModel model)
        {
            VerificationRules.Validate(ModelState, "Course", model.Course.LastVerifiedDate, model.Course.OfficialSourceId);

            if (!ModelState.IsValid)
            {
                model.Sources = await BuildSourcesAsync(model.Course.OfficialSourceId);
                return View(model);
            }

            // Se crea un objeto NUEVO con los campos permitidos (el id lo pone la BD).
            var course = new Course();
            CopyFields(model.Course, course);
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Curso \"{course.Name}\" creado.";
            await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var course = await _context.Courses.AsNoTracking().FirstOrDefaultAsync(c => c.CourseId == id);
            if (course == null) return NotFound();

            var model = new CourseFormViewModel { Course = course };
            model.Sources = await BuildSourcesAsync(course.OfficialSourceId);
            return View(model);
        }

        // POST: /Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourseFormViewModel model)
        {
            VerificationRules.Validate(ModelState, "Course", model.Course.LastVerifiedDate, model.Course.OfficialSourceId);

            if (!ModelState.IsValid)
            {
                model.Course.CourseId = id;
                model.Sources = await BuildSourcesAsync(model.Course.OfficialSourceId);
                return View(model);
            }

            // Se busca el registro REAL por el id de la ruta y se copian los campos uno por uno.
            // (No usamos _context.Update(model.Course): eso guardaría lo que venga del formulario.)
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            CopyFields(model.Course, course);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Curso \"{course.Name}\" actualizado.";
            await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Courses/Delete/5  → pantalla de confirmación.
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var course = await _context.Courses
                .AsNoTracking()
                .Include(c => c.OfficialSource)
                .FirstOrDefaultAsync(c => c.CourseId == id);
            if (course == null) return NotFound();

            ViewBag.UsageCount = await CountUsageAsync(course.CourseId);
            return View(course);
        }

        // POST: /Courses/Delete/5
        // Regla: si el curso está EN USO (perfiles o presupuestos lo apuntan) NO se borra:
        // se DESACTIVA. Así no se rompen los datos de los estudiantes.
        // Si nadie lo usa, se borra de verdad.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            if (await CountUsageAsync(id) > 0)
            {
                course.IsActive = false;
                await _context.SaveChangesAsync();
                TempData["Warning"] = $"El curso \"{course.Name}\" está en uso, así que se DESACTIVÓ en lugar de borrarse. Ya no aparece en la calculadora.";
                await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Warning"]!);
            }
            else
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Curso \"{course.Name}\" eliminado.";
                await Auditor.LogAsync(_context, User, Auditor.Catalog, (string)TempData["Success"]!);
            }

            return RedirectToAction(nameof(Index));
        }

        // ==================== Métodos de ayuda ====================

        // ¿Cuántos perfiles y presupuestos usan este curso?
        private async Task<int> CountUsageAsync(int courseId)
        {
            return await _context.StudentProfiles.CountAsync(p => p.PreferredCourseId == courseId)
                 + await _context.BudgetEstimates.CountAsync(b => b.CourseId == courseId);
        }

        // Lista blanca de campos que el Admin puede cambiar.
        private static void CopyFields(Course from, Course to)
        {
            to.Name = from.Name.Trim();
            to.SchoolName = from.SchoolName.Trim();
            to.City = from.City.Trim();
            to.WeeklyHours = from.WeeklyHours;
            to.WeeklyPriceEur = from.WeeklyPriceEur;
            to.Description = from.Description?.Trim();
            to.IsActive = from.IsActive;
            to.OfficialSourceId = from.OfficialSourceId;
            to.LastVerifiedDate = from.LastVerifiedDate?.Date;
        }

        private async Task<SelectList> BuildSourcesAsync(int? selectedId)
        {
            var sources = await _context.OfficialSources.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
            return new SelectList(sources, "OfficialSourceId", "Name", selectedId);
        }
    }
}
