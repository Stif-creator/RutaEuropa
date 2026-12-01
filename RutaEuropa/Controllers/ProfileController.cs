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
    [Authorize]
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
                model.Phone = profile.Phone;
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

            if (!ModelState.IsValid)
            {
                model.Courses = await BuildCourseListAsync(model.PreferredCourseId);
                return View(model);
            }

            var profile = await _context.StudentProfiles.FirstOrDefaultAsync(p => p.UserId == CurrentUserId);
            if (profile == null)
            {
                profile = new StudentProfile { UserId = CurrentUserId };
                _context.StudentProfiles.Add(profile);
            }

            // Copiamos campo por campo (nada de Update(entidad del formulario)).
            profile.Phone = model.Phone?.Trim();
            profile.BirthDate = model.BirthDate;
            profile.CityOfResidence = model.CityOfResidence?.Trim();
            profile.Occupation = model.Occupation?.Trim();
            profile.DesiredStartDate = model.DesiredStartDate;
            profile.CourseWeeks = model.CourseWeeks;
            profile.PreferredCourseId = model.PreferredCourseId;
            profile.HasPreviousVisaRefusal = model.HasPreviousVisaRefusal;
            profile.PlansToWork = model.PlansToWork;
            profile.Notes = model.Notes?.Trim();

            await _context.SaveChangesAsync();

            TempData["Success"] = "Tu perfil se guardó correctamente.";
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
