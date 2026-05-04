using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SecureSoccerTournamentSystem.Data;
using SecureSoccerTournamentSystem.Models;
using SecureSoccerTournamentSystem.Services;
using SecureSoccerTournamentSystem.ViewModels;

namespace SecureSoccerTournamentSystem.Controllers
{
    [Authorize]
    public class RegistrationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UploadService _uploadService;
        private readonly AuditLogService _auditLogService;

        public RegistrationController(
            AppDbContext context,
            UploadService uploadService,
            AuditLogService auditLogService)
        {
            _context = context;
            _uploadService = uploadService;
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public async Task<IActionResult> RegisterTeam()
        {
            var tournaments = await _context.Tournaments.OrderBy(t => t.TournamentDate).ToListAsync();

            var model = new TeamRegistrationViewModel
            {
                TournamentOptions = tournaments.Select(t => new SelectListItem
                {
                    Value = t.TournamentId.ToString(),
                    Text = $"{t.TournamentName} - {t.Location}"
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterTeam(TeamRegistrationViewModel model)
        {
            model.TournamentOptions = await _context.Tournaments
                .OrderBy(t => t.TournamentDate)
                .Select(t => new SelectListItem
                {
                    Value = t.TournamentId.ToString(),
                    Text = $"{t.TournamentName} - {t.Location}"
                })
                .ToListAsync();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var uploadResult = await _uploadService.SaveDocumentAsync(model.DocumentFile!);

            if (!uploadResult.Success)
            {
                ModelState.AddModelError(string.Empty, uploadResult.Message);
                await _auditLogService.LogAsync(userId, "Upload Failed", uploadResult.Message);
                return View(model);
            }

            var team = new Team
            {
                TeamName = model.TeamName,
                CoachName = model.CoachName,
                ManagerUserId = userId,
                CreatedAt = DateTime.Now
            };

            _context.Teams.Add(team);
            await _context.SaveChangesAsync();

            var registration = new Registration
            {
                TeamId = team.TeamId,
                TournamentId = model.TournamentId,
                DocumentFileName = uploadResult.FileName,
                DocumentPath = uploadResult.FilePath,
                Status = "Pending",
                SubmittedAt = DateTime.Now
            };

            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();

            await _auditLogService.LogAsync(userId, "Team Registration Submitted", $"Team {team.TeamName} registered.");

            TempData["Success"] = "Team registration submitted successfully.";

            return RedirectToAction(nameof(MyRegistrations));
        }

        public async Task<IActionResult> MyRegistrations()
        {
            int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var data = await (from r in _context.Registrations
                              join t in _context.Teams on r.TeamId equals t.TeamId
                              join tour in _context.Tournaments on r.TournamentId equals tour.TournamentId
                              where t.ManagerUserId == userId
                              select new MyRegistrationItem
                              {
                                  RegistrationId = r.RegistrationId,
                                  TeamName = t.TeamName,
                                  TournamentName = tour.TournamentName,
                                  Status = r.Status,
                                  SubmittedAt = r.SubmittedAt,
                                  DocumentPath = r.DocumentPath
                              }).ToListAsync();

            return View(data);
        }
    }

    public class MyRegistrationItem
    {
        public int RegistrationId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string TournamentName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
        public string DocumentPath { get; set; } = string.Empty;
    }
}