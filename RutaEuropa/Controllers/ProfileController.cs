using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Models;
using RutaEuropa.Models.ViewModels;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // Perfil del usuario logueado. No hay ningún "id" en las rutas:
    // siempre se trabaja con el perfil del UserId que viene en la cookie.
    [Authorize(Roles = "Student")] // pantallas del estudiante: el asesor y el Admin tienen las suyas
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;

        public ProfileController(AppDbContext context)
        {
            _context = context;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Profile
        public async Task<IActionResult> Index()
        {
            var profile = await _context.StudentProfiles
                .AsNoTracking()
                .Include(p => p.PreferredCourse)
                .FirstOrDefaultAsync(p => p.UserId == CurrentUserId);

            ViewBag.Percent = ProfileCompletion.Calculate(profile);

            // Aviso: quiere trabajar pero eligió menos semanas que el mínimo configurado.
            int minWeeks = await WorkPermissionRule.GetMinWeeksAsync(_context);
            if (profile != null && WorkPermissionRule.IsBelowMinimum(profile.PlansToWork, profile.CourseWeeks, minWeeks))
                ViewBag.WorkWarning = WorkPermissionRule.WarningText(profile.CourseWeeks!.Value, minWeeks);

            // Si aún no tiene perfil (p. ej. el Admin), mostramos uno vacío.
            return View(profile ?? new StudentProfile { UserId = CurrentUserId });
        }

        // GET: /Profile/Edit
        public async Task<IActionResult> Edit()
        {
            var profile = await _context.StudentProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == CurrentUserId);

            var model = new ProfileViewModel();
            if (profile != null)
            {
                // Teléfonos guardados antes del cambio ("+591 7000...") se separan en prefijo + número.
                if (string.IsNullOrEmpty(profile.PhonePrefix))
                {
                    var (prefix, number) = PhoneCountries.Split(profile.Phone);
                    model.PhonePrefix = prefix ?? PhoneCountries.DefaultPrefix;
                    model.Phone = number;
                }
                else
                {
                    model.PhonePrefix = profile.PhonePrefix;
                    model.Phone = profile.Phone;
                }
                model.BirthDate = profile.BirthDate;
                model.CityOfResidence = profile.CityOfResidence;
                model.Occupation = profile.Occupation;
                model.DesiredStartDate = profile.DesiredStartDate;
                model.CourseWeeks = profile.CourseWeeks;
                model.PreferredCourseId = profile.PreferredCourseId;
                model.HasPreviousVisaRefusal = profile.HasPreviousVisaRefusal;
                model.PlansToWork = profile.PlansToWork;
                model.Notes = profile.Notes;
            }

            model.Courses = await BuildCourseListAsync(model.PreferredCourseId);
            model.MinWeeksForWork = await WorkPermissionRule.GetMinWeeksAsync(_context);
            return View(model);
        }

        // POST: /Profile/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProfileViewModel model)
        {
            // El curso elegido debe existir y estar activo (o ser el que ya tenía guardado).
            if (model.PreferredCourseId.HasValue)
            {
                bool courseOk = await _context.Courses.AnyAsync(c => c.CourseId == model.PreferredCourseId && c.IsActive)
                    || await _context.StudentProfiles.AnyAsync(p => p.UserId == CurrentUserId && p.PreferredCourseId == model.PreferredCourseId);
                if (!courseOk)
                    ModelState.AddModelError(nameof(model.PreferredCourseId), "El curso elegido no está disponible.");
            }

            int minWeeks = await WorkPermissionRule.GetMinWeeksAsync(_context);

            if (!ModelState.IsValid)
            {
                model.Courses = await BuildCourseListAsync(model.PreferredCourseId);
                model.MinWeeksForWork = minWeeks;
                return View(model);
            }

            var profile = await _context.StudentProfiles.FirstOrDefaultAsync(p => p.UserId == CurrentUserId);
            if (profile == null)
            {
                profile = new StudentProfile { UserId = CurrentUserId };
                _context.StudentProfiles.Add(profile);
            }

            // Copiamos campo por campo (nada de Update(entidad del formulario)).
            bool hasPhone = !string.IsNullOrWhiteSpace(model.Phone);
            profile.PhonePrefix = hasPhone ? model.PhonePrefix : null;
            profile.Phone = hasPhone ? model.Phone!.Trim() : null;
            profile.BirthDate = model.BirthDate;
            profile.CityOfResidence = model.CityOfResidence?.Trim();
            profile.Occupation = model.Occupation?.Trim();
            profile.DesiredStartDate = model.DesiredStartDate;
            profile.CourseWeeks = model.CourseWeeks;
            profile.PreferredCourseId = model.PreferredCourseId;
            profile.HasPreviousVisaRefusal = model.HasPreviousVisaRefusal;
            profile.PlansToWork = model.PlansToWork;
            profile.Notes = model.Notes?.Trim();

            Auditor.Add(_context, User, Auditor.Profile, "Actualizó su perfil");

            // Aviso en la campanita (una sola vez mientras no lo lea) si quiere trabajar con pocas semanas.
            if (WorkPermissionRule.IsBelowMinimum(profile.PlansToWork, profile.CourseWeeks, minWeeks))
                Notifier.AddOnce(_context, CurrentUserId,
                    $"Revisa tu decisión: elegiste {profile.CourseWeeks} semanas y planeas trabajar (mínimo orientativo: {minWeeks}).",
                    "/Profile", Notifier.KindWarning);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Tu perfil se guardó correctamente.";

            // Se le avisa de la decisión que está tomando (no se bloquea: es su elección).
            if (WorkPermissionRule.IsBelowMinimum(profile.PlansToWork, profile.CourseWeeks, minWeeks))
                TempData["Warning"] = WorkPermissionRule.WarningText(profile.CourseWeeks!.Value, minWeeks);
            return RedirectToAction(nameof(Index));
        }

        // Combo con los cursos activos (+ el que ya tenía elegido, aunque se haya desactivado).
        private async Task<SelectList> BuildCourseListAsync(int? selectedId)
        {
            var courses = await _context.Courses
                .AsNoTracking()
                .Where(c => c.IsActive || c.CourseId == selectedId)
                .OrderBy(c => c.Name)
                .Select(c => new { c.CourseId, Text = c.Name + " · " + c.SchoolName + " (" + c.City + ")" })
                .ToListAsync();

            return new SelectList(courses, "CourseId", "Text", selectedId);
        }
    }
}
