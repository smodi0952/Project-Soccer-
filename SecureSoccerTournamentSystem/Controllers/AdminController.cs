using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureSoccerTournamentSystem.Data;
using SecureSoccerTournamentSystem.Models;
using SecureSoccerTournamentSystem.Services;

namespace SecureSoccerTournamentSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        private readonly AuditLogService _auditLogService;

        public AdminController(AppDbContext context, AuditLogService auditLogService)
        {
            _context = context;
            _auditLogService = auditLogService;
        }

        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TournamentCount = await _context.Tournaments.CountAsync();
            ViewBag.RegistrationCount = await _context.Registrations.CountAsync();
            ViewBag.PendingCount = await _context.Registrations.CountAsync(r => r.Status == "Pending");
            return View();
        }

        [HttpGet]
        public IActionResult CreateTournament()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateTournament(Tournament model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            model.CreatedByAdminId = adminId;
            model.CreatedAt = DateTime.Now;

            _context.Tournaments.Add(model);
            await _context.SaveChangesAsync();

            await _auditLogService.LogAsync(adminId, "Tournament Created", model.TournamentName);

            return RedirectToAction(nameof(ManageTournaments));
        }

        public async Task<IActionResult> ManageTournaments()
        {
            var tournaments = await _context.Tournaments.OrderByDescending(t => t.CreatedAt).ToListAsync();
            return View(tournaments);
        }

        public async Task<IActionResult> ReviewRegistrations()
        {
            var registrations = await (from r in _context.Registrations
                                       join team in _context.Teams on r.TeamId equals team.TeamId
                                       join tour in _context.Tournaments on r.TournamentId equals tour.TournamentId
                                       select new AdminRegistrationItem
                                       {
                                           RegistrationId = r.RegistrationId,
                                           TeamName = team.TeamName,
                                           CoachName = team.CoachName,
                                           TournamentName = tour.TournamentName,
                                           Status = r.Status,
                                           DocumentPath = r.DocumentPath,
                                           SubmittedAt = r.SubmittedAt
                                       }).ToListAsync();

            return View(registrations);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var registration = await _context.Registrations.FirstOrDefaultAsync(r => r.RegistrationId == id);

            if (registration == null)
            {
                return NotFound();
            }

            if (status != "Approved" && status != "Rejected")
            {
                return BadRequest();
            }

            registration.Status = status;
            await _context.SaveChangesAsync();

            int adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _auditLogService.LogAsync(adminId, "Registration Status Updated", $"Registration {id} changed to {status}");

            return RedirectToAction(nameof(ReviewRegistrations));
        }
    }

    public class AdminRegistrationItem
    {
        public int RegistrationId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string CoachName { get; set; } = string.Empty;
        public string TournamentName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string DocumentPath { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
    }
}