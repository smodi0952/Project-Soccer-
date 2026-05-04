using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureSoccerTournamentSystem.Data;

namespace SecureSoccerTournamentSystem.Controllers
{
    [Authorize]
    public class TournamentController : Controller
    {
        private readonly AppDbContext _context;

        public TournamentController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? search, string? location)
        {
            var query = _context.Tournaments.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(t => t.TournamentName.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(location))
            {
                query = query.Where(t => t.Location.Contains(location));
            }

            var tournaments = await query.OrderBy(t => t.TournamentDate).ToListAsync();
            return View(tournaments);
        }

        public async Task<IActionResult> Details(int id)
        {
            var tournament = await _context.Tournaments.FirstOrDefaultAsync(t => t.TournamentId == id);

            if (tournament == null)
            {
                return NotFound();
            }

            return View(tournament);
        }
    }
}