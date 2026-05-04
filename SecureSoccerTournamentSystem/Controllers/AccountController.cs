using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SecureSoccerTournamentSystem.Data;
using SecureSoccerTournamentSystem.Models;
using SecureSoccerTournamentSystem.Services;
using SecureSoccerTournamentSystem.ViewModels;

namespace SecureSoccerTournamentSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordService _passwordService;
        private readonly AuditLogService _auditLogService;

        public AccountController(
            AppDbContext context,
            PasswordService passwordService,
            AuditLogService auditLogService)
        {
            _context = context;
            _passwordService = passwordService;
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool exists = await _context.Users.AnyAsync(u => u.Email == model.Email);
            if (exists)
            {
                ModelState.AddModelError(string.Empty, "This email is already registered.");
                return View(model);
            }

            var user = new User
            {
                FullName = model.FullName,
                Email = model.Email,
                PasswordHash = _passwordService.HashPassword(model.Password),
                RoleId = 2,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            await _auditLogService.LogAsync(user.UserId, "User Registration", $"New user registered: {user.Email}");

            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string loginType)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user == null || !_passwordService.VerifyPassword(model.Password, user.PasswordHash))
            {
                await _auditLogService.LogAsync(null, "Failed Login", $"Failed login attempt for email: {model.Email}");
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View(model);
            }

            if (loginType == "admin" && user.RoleId != 1)
            {
                ModelState.AddModelError(string.Empty, "You are not authorized as admin.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "User")
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            await _auditLogService.LogAsync(user.UserId, "Successful Login", $"User logged in: {user.Email}");

            if (user.Role?.RoleName == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            return RedirectToAction("Index", "Tournament");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}