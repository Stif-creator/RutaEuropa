using System.Globalization;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RutaEuropa.Data;
using RutaEuropa.Models;
using RutaEuropa.Models.Enums;
using RutaEuropa.Models.ViewModels;
using RutaEuropa.Services;

namespace RutaEuropa.Controllers
{
    // Calculadora de presupuesto y "Mis presupuestos".
    // Regla de oro: PAGOS y FONDOS A DEMOSTRAR se calculan y se muestran por separado.
    [Authorize(Roles = "Student")] // pantallas del estudiante: el asesor y el Admin tienen las suyas
    public class BudgetController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ExchangeRateService _fx;

        public BudgetController(AppDbContext context, ExchangeRateService fx)
        {
            _context = context;
            _fx = fx;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // GET: /Budget  → formulario vacío, precargado con el perfil.
        public async Task<IActionResult> Index()
        {
            var profile = await _context.StudentProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == CurrentUserId);

            var model = new BudgetViewModel
            {
                CourseId = profile?.PreferredCourseId,
                Weeks = profile?.CourseWeeks
            };

            await FillFormDataAsync(model);
            return View(model);
        }

        // POST: /Budget  → calcula y muestra el resultado (todavía NO guarda nada).
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(BudgetViewModel model)
        {
            if (ModelState.IsValid)
            {
                model.Result = await CalculateAsync(model);
            }

            await FillFormDataAsync(model);
            return View(model);
        }

        // POST: /Budget/Save  → vuelve a calcular en el servidor y guarda la "foto".
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(BudgetViewModel model)
        {
            BudgetResult? result = ModelState.IsValid ? await CalculateAsync(model) : null;
            if (result == null)
            {
                await FillFormDataAsync(model);
                return View(nameof(Index), model);
            }

            var estimate = new BudgetEstimate
            {
                UserId = CurrentUserId,               // del claim, nunca del formulario
                CourseId = model.CourseId,
                Weeks = model.Weeks!.Value,
                TotalPaymentsEur = result.TotalPaymentsEur,
                TotalFundsEur = result.TotalFundsEur,
                CreatedAt = DateTime.Now,
                // Cada línea copia concepto y monto: si mañana cambia un precio, este presupuesto no cambia.
                Lines = result.PaymentLines.Concat(result.FundLines)
                    .Select(l => new BudgetEstimateLine
                    {
                        Concept = l.Concept.Length > 200 ? l.Concept[..200] : l.Concept,
                        AmountEur = l.AmountEur,
                        CostType = l.CostType
                    })
                    .ToList()
            };

            _context.BudgetEstimates.Add(estimate);
            Auditor.Add(_context, User, Auditor.Budgets,
                $"Guardó un presupuesto de {estimate.Weeks} semanas (pagos € {estimate.TotalPaymentsEur:N2} · fondos € {estimate.TotalFundsEur:N2})");
            await _context.SaveChangesAsync();

            TempData["Success"] = "Presupuesto guardado.";
            return RedirectToAction(nameof(Details), new { id = estimate.BudgetEstimateId });
        }

        // GET: /Budget/List  → "Mis presupuestos".
        // Reporte con LINQ al estilo de la guía: group by ... into ... select new ViewModel.
        // Agrupa las líneas por presupuesto y suma pagos y fondos POR SEPARADO.
        public async Task<IActionResult> List()
        {
            int userId = CurrentUserId;

            var summaries = await (
                from l in _context.BudgetEstimateLines
                where l.BudgetEstimate!.UserId == userId          // solo MIS presupuestos
                group l by new
                {
                    l.BudgetEstimateId,
                    l.BudgetEstimate!.CreatedAt,
                    l.BudgetEstimate.Weeks,
                    CourseName = l.BudgetEstimate.Course != null ? l.BudgetEstimate.Course.Name : "(curso eliminado)"
                } into g
                orderby g.Key.CreatedAt descending
                select new BudgetSummaryViewModel
                {
                    BudgetEstimateId = g.Key.BudgetEstimateId,
                    CreatedAt = g.Key.CreatedAt,
                    CourseName = g.Key.CourseName,
                    Weeks = g.Key.Weeks,
                    LineCount = g.Count(),
                    TotalPaymentsEur = g.Sum(x => x.CostType == CostType.Payment ? x.AmountEur : 0m),
                    TotalFundsEur = g.Sum(x => x.CostType == CostType.ProofOfFunds ? x.AmountEur : 0m)
                })
                .AsNoTracking()
                .ToListAsync();

            return View(summaries);
        }

        // GET: /Budget/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var estimate = await FindOwnEstimateAsync(id.Value);
            // Si el presupuesto es de otro usuario, respondemos igual que si no existiera.
            if (estimate == null) return NotFound();

            ViewBag.EurToBobRate = await GetEurToBobRateAsync();
            return View(estimate);
        }

        // GET: /Budget/ExportCsv/5  → descarga el presupuesto como CSV (se abre en Excel).
        public async Task<IActionResult> ExportCsv(int? id)
        {
            if (id == null) return NotFound();

            var estimate = await FindOwnEstimateAsync(id.Value);
            if (estimate == null) return NotFound();

            // Formato boliviano/español: coma decimal y ";" como separador (así lo espera Excel en español).
            var es = CultureInfo.GetCultureInfo("es-BO");
            string Money(decimal v) => v.ToString("0.00", es);
            string Clean(string s) => s.Replace(";", ",").Replace("\"", "'");

            var payments = estimate.Lines!.Where(l => l.CostType == CostType.Payment).OrderBy(l => l.BudgetEstimateLineId).ToList();
            var funds = estimate.Lines!.Where(l => l.CostType == CostType.ProofOfFunds).OrderBy(l => l.BudgetEstimateLineId).ToList();

            // Diseño HORIZONTAL: los datos generales van como encabezados de columna (una fila de títulos
            // y una de valores) y los dos bloques van lado a lado: Pagos en A–B, Fondos en D–E.
            // Un CSV no guarda negritas ni colores, así que los títulos de sección van en MAYÚSCULAS con ■.
            var sb = new StringBuilder();
            sb.AppendLine("■ RUTA EUROPA - PRESUPUESTO ESTIMADO");
            sb.AppendLine();

            sb.AppendLine("■ DATOS DEL PRESUPUESTO");
            sb.AppendLine("Curso;Semanas;Total a pagar (EUR);Fondos a demostrar (EUR);Fecha");
            // La fecha va como texto ("24 de noviembre de 2026, 09:16") y en la última columna:
            // así Excel no la convierte en número y no aparece "########".
            sb.AppendLine($"{Clean(estimate.Course?.Name ?? "(curso eliminado)")};{estimate.Weeks};" +
                          $"{Money(estimate.TotalPaymentsEur)};{Money(estimate.TotalFundsEur)};" +
                          $"{estimate.CreatedAt.ToString("d 'de' MMMM 'de' yyyy, HH:mm", es)}");
            sb.AppendLine();

            sb.AppendLine("■ LO QUE PAGARÁS (Pagos);;;■ LO QUE DEBES TENER DISPONIBLE / DEMOSTRAR (Fondos)");
            sb.AppendLine("Concepto;Monto (EUR);;Concepto;Monto (EUR)");
            int rows = Math.Max(payments.Count, funds.Count);
            for (int i = 0; i < rows; i++)
            {
                string left = i < payments.Count ? $"{Clean(payments[i].Concept)};{Money(payments[i].AmountEur)}" : ";";
                string right = i < funds.Count ? $"{Clean(funds[i].Concept)};{Money(funds[i].AmountEur)}" : ";";
                sb.AppendLine($"{left};;{right}");
            }
            sb.AppendLine($"TOTAL A PAGAR;{Money(estimate.TotalPaymentsEur)};;TOTAL FONDOS A DEMOSTRAR;{Money(estimate.TotalFundsEur)}");
            sb.AppendLine();

            sb.AppendLine("■ NOTAS");
            sb.AppendLine("Los fondos NO son un pago: es dinero que debes poder demostrar. Los dos totales no se suman.");
            sb.AppendLine("Información orientativa: no garantiza resultados migratorios. Verifica siempre en fuentes oficiales.");

            // El "preámbulo" UTF-8 (BOM) hace que Excel muestre bien las tildes.
            byte[] bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
            return File(bytes, "text/csv", $"presupuesto_{estimate.BudgetEstimateId}.csv");
        }

        // ==================== Métodos de ayuda ====================

        // Busca un presupuesto SOLO si pertenece al usuario logueado.
        private Task<BudgetEstimate?> FindOwnEstimateAsync(int id)
        {
            return _context.BudgetEstimates
                .AsNoTracking()
                .Include(b => b.Course)
                .Include(b => b.Lines)
                .FirstOrDefaultAsync(b => b.BudgetEstimateId == id && b.UserId == CurrentUserId);
        }

        // Carga de la BD lo elegido (solo registros ACTIVOS) y llama al calculador.
        // Devuelve null y agrega un error si el curso no es válido.
        private async Task<BudgetResult?> CalculateAsync(BudgetViewModel model)
        {
            var course = await _context.Courses
                .AsNoTracking()
                .Include(c => c.OfficialSource)
                .FirstOrDefaultAsync(c => c.CourseId == model.CourseId && c.IsActive);

            if (course == null)
            {
                ModelState.AddModelError(nameof(model.CourseId), "El curso elegido no está disponible.");
                return null;
            }

            var services = await _context.AgencyServices
                .AsNoTracking()
                .Where(s => s.IsActive && model.SelectedServiceIds.Contains(s.AgencyServiceId))
                .OrderBy(s => s.Name)
                .ToListAsync();

            // Obligatorios: siempre entran. Opcionales: solo si se marcaron.
            var costItems = await _context.CostItems
                .AsNoTracking()
                .Include(c => c.OfficialSource)
                .Where(c => c.IsActive && (c.IsMandatory || model.SelectedCostItemIds.Contains(c.CostItemId)))
                .OrderBy(c => c.CostItemId)
                .ToListAsync();

            return BudgetCalculator.Calculate(course, model.Weeks!.Value, services, costItems);
        }

        // Llena combos y listas de casillas que necesita la vista.
        private async Task FillFormDataAsync(BudgetViewModel model)
        {
            var courses = await _context.Courses
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .Select(c => new { c.CourseId, Text = c.Name + " · " + c.SchoolName + " (€ " + c.WeeklyPriceEur + "/sem)" })
                .ToListAsync();
            model.Courses = new SelectList(courses, "CourseId", "Text", model.CourseId);

            model.Services = await _context.AgencyServices
                .AsNoTracking()
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .ToListAsync();

            var costItems = await _context.CostItems
                .AsNoTracking()
                .Where(c => c.IsActive)
                .OrderBy(c => c.CostItemId)
                .ToListAsync();
            model.MandatoryCostItems = costItems.Where(c => c.IsMandatory).ToList();
            model.OptionalCostItems = costItems.Where(c => !c.IsMandatory).ToList();

            model.EurToBobRate = await GetEurToBobRateAsync();

            // Aviso si el estudiante quiere trabajar pero calcula con menos semanas que el mínimo.
            bool plansToWork = await _context.StudentProfiles.AsNoTracking()
                .Where(p => p.UserId == CurrentUserId)
                .Select(p => p.PlansToWork)
                .FirstOrDefaultAsync();
            int minWeeks = await WorkPermissionRule.GetMinWeeksAsync(_context);
            if (WorkPermissionRule.IsBelowMinimum(plansToWork, model.Weeks, minWeeks))
                ViewBag.WorkWarning = WorkPermissionRule.WarningText(model.Weeks!.Value, minWeeks);
        }

        // Tipo de cambio opcional. Si el Admin no lo cargó (o es inválido), devuelve null y no se muestra.
        // Tipo de cambio (en tiempo real o manual, según Configuración). También deja los detalles
        // (fuente, hora, dólar paralelo) en ViewBag.Fx para mostrarlos debajo de los totales.
        private async Task<decimal?> GetEurToBobRateAsync()
        {
            var info = await _fx.GetAsync(_context);
            ViewBag.Fx = info;
            return info?.EurToBob;
        }
    }
}
