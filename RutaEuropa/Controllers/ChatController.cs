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
    // Chat entre el estudiante y el asesor (rol Advisor).
    //   Estudiante: /Chat                    → su única conversación.
    //   Asesor (rol Advisor): /Chat/Inbox              → bandeja con todas las conversaciones.
    //               /Chat/Conversation/5     → conversación con el estudiante 5.
    // "En vivo" sin librerías: la página pregunta cada 5 segundos (/Chat/Poll) si hay mensajes nuevos.
    [Authorize]
    public class ChatController : Controller
    {
        private const int MaxLength = 2000;

        private readonly AppDbContext _context;

        public ChatController(AppDbContext context)
        {
            _context = context;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        private bool IsAdvisor => User.IsInRole(DbSeeder.RoleAdvisor);

        // ==================== Estudiante ====================

        // GET: /Chat
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Index()
        {
            await MarkAsReadAsync(CurrentUserId, readerIsAdvisor: false);
            return View("Conversation", new ChatViewModel
            {
                StudentUserId = CurrentUserId,
                StudentName = User.Identity!.Name ?? string.Empty,
                IsAdvisorView = false,
                Messages = await LoadMessagesAsync(CurrentUserId, afterId: 0)
            });
        }

        // POST: /Chat/Send  → el estudiante escribe en SU conversación (el id sale del claim).
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Send(string? newMessage)
        {
            string? body = Clean(newMessage);
            if (body == null)
            {
                TempData["Warning"] = "Escribe un mensaje antes de enviarlo.";
                return RedirectToAction(nameof(Index));
            }

            _context.AdvisorMessages.Add(new AdvisorMessage
            {
                StudentUserId = CurrentUserId,
                SenderUserId = CurrentUserId,
                IsFromAdvisor = false,
                Body = body,
                SentAt = DateTime.Now
            });
            Auditor.Add(_context, User, Auditor.Chat, "Envió un mensaje al asesor");
            Notifier.AddForAdvisors(_context, $"Nuevo mensaje de {User.Identity!.Name} en el chat.",
                $"/Chat/Conversation/{CurrentUserId}", Notifier.KindMessage);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ==================== Asesor (Admin) ====================

        // GET: /Chat/Inbox  → una fila por estudiante, la más reciente arriba (LINQ group by).
        [Authorize(Roles = "Advisor")]
        public async Task<IActionResult> Inbox()
        {
            var conversations = await _context.AdvisorMessages
                .AsNoTracking()
                .GroupBy(m => m.StudentUserId)
                .Select(g => new
                {
                    StudentUserId = g.Key,
                    LastId = g.Max(m => m.AdvisorMessageId),
                    Unread = g.Count(m => !m.IsFromAdvisor && m.ReadAt == null)
                })
                .ToListAsync();

            var lastIds = conversations.Select(c => c.LastId).ToList();
            var lastMessages = await _context.AdvisorMessages
                .AsNoTracking()
                .Include(m => m.Student)
                .Where(m => lastIds.Contains(m.AdvisorMessageId))
                .ToDictionaryAsync(m => m.AdvisorMessageId);

            var model = new ChatInboxViewModel
            {
                Conversations = conversations
                    .Select(c =>
                    {
                        var last = lastMessages[c.LastId];
                        return new ChatInboxItemViewModel
                        {
                            StudentUserId = c.StudentUserId,
                            StudentName = last.Student?.FullName ?? "(estudiante)",
                            StudentEmail = last.Student?.Email ?? string.Empty,
                            LastMessage = last.Body.Length > 90 ? last.Body[..90] + "…" : last.Body,
                            LastMessageAt = last.SentAt,
                            LastFromAdvisor = last.IsFromAdvisor,
                            Unread = c.Unread
                        };
                    })
                    .OrderByDescending(c => c.Unread > 0)
                    .ThenByDescending(c => c.LastMessageAt)
                    .ToList(),
                Students = new SelectList(
                    await _context.Users.AsNoTracking()
                        .Where(u => u.IsActive && u.Rol!.RolName == DbSeeder.RoleStudent)
                        .OrderBy(u => u.FullName)
                        .Select(u => new { u.UserId, Text = u.FullName + " (" + u.Email + ")" })
                        .ToListAsync(),
                    "UserId", "Text")
            };

            return View(model);
        }

        // GET: /Chat/Conversation/5
        [Authorize(Roles = "Advisor")]
        public async Task<IActionResult> Conversation(int id)
        {
            var student = await FindStudentAsync(id);
            if (student == null)
                return NotFound();

            await MarkAsReadAsync(id, readerIsAdvisor: true);
            return View(new ChatViewModel
            {
                StudentUserId = id,
                StudentName = student.FullName,
                StudentEmail = student.Email,
                IsAdvisorView = true,
                Messages = await LoadMessagesAsync(id, afterId: 0)
            });
        }

        // POST: /Chat/Reply  → el asesor responde; el estudiante recibe un aviso en la campanita.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Advisor")]
        public async Task<IActionResult> Reply(int studentUserId, string? newMessage)
        {
            var student = await FindStudentAsync(studentUserId);
            if (student == null)
                return NotFound();

            string? body = Clean(newMessage);
            if (body == null)
            {
                TempData["Warning"] = "Escribe un mensaje antes de enviarlo.";
                return RedirectToAction(nameof(Conversation), new { id = studentUserId });
            }

            _context.AdvisorMessages.Add(new AdvisorMessage
            {
                StudentUserId = studentUserId,
                SenderUserId = CurrentUserId,
                IsFromAdvisor = true,
                Body = body,
                SentAt = DateTime.Now
            });
            Notifier.AddOnce(_context, studentUserId, "Tu asesor te respondió en el chat.", "/Chat", Notifier.KindMessage);
            Auditor.Add(_context, User, Auditor.Chat, $"Respondió en el chat a {student.FullName}");
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Conversation), new { id = studentUserId });
        }

        // ==================== Ambos ====================

        // GET: /Chat/Poll?studentUserId=5&afterId=12  → JSON con los mensajes nuevos (después del 12).
        // El estudiante solo puede pedir SU conversación: el parámetro se ignora y se usa el claim.
        public async Task<IActionResult> Poll(int studentUserId, int afterId)
        {
            int conversationId;
            if (IsAdvisor)
            {
                if (await FindStudentAsync(studentUserId) == null) return NotFound();
                conversationId = studentUserId;
            }
            else
            {
                conversationId = CurrentUserId;
            }

            var messages = await LoadMessagesAsync(conversationId, afterId);
            if (messages.Count > 0)
                await MarkAsReadAsync(conversationId, readerIsAdvisor: IsAdvisor);

            return Json(messages);
        }

        // ==================== Ayudantes ====================

        private async Task<List<ChatMessageViewModel>> LoadMessagesAsync(int studentUserId, int afterId)
        {
            return await _context.AdvisorMessages
                .AsNoTracking()
                .Where(m => m.StudentUserId == studentUserId && m.AdvisorMessageId > afterId)
                .OrderBy(m => m.AdvisorMessageId)
                .Select(m => new ChatMessageViewModel
                {
                    Id = m.AdvisorMessageId,
                    Body = m.Body,
                    FromAdvisor = m.IsFromAdvisor,
                    SenderName = m.IsFromAdvisor ? "Asesor · " + m.Sender!.FullName : m.Sender!.FullName,
                    SentAt = m.SentAt.ToString("dd/MM/yyyy HH:mm")
                })
                .ToListAsync();
        }

        // Marca como leídos los mensajes que le llegaron a quien está mirando la conversación.
        private async Task MarkAsReadAsync(int studentUserId, bool readerIsAdvisor)
        {
            // El asesor lee los del estudiante; el estudiante lee los del asesor.
            await _context.AdvisorMessages
                .Where(m => m.StudentUserId == studentUserId && m.ReadAt == null && m.IsFromAdvisor != readerIsAdvisor)
                .ExecuteUpdateAsync(s => s.SetProperty(m => m.ReadAt, DateTime.Now));
        }

        private async Task<User?> FindStudentAsync(int userId) =>
            await _context.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.UserId == userId && u.Rol!.RolName == DbSeeder.RoleStudent);

        private static string? Clean(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            text = text.Trim();
            return text.Length <= MaxLength ? text : text[..MaxLength];
        }
    }
}
