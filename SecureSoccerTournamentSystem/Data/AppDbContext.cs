using Microsoft.EntityFrameworkCore;
using SecureSoccerTournamentSystem.Models;
using System.Data;

namespace SecureSoccerTournamentSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Role> Roles => Set<Role>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Tournament> Tournaments => Set<Tournament>();
        public DbSet<Team> Teams => Set<Team>();
        public DbSet<Registration> Registrations => Set<Registration>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    }
}