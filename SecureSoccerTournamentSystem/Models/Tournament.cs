using System.ComponentModel.DataAnnotations;

namespace SecureSoccerTournamentSystem.Models
{
    public class Tournament
    {
        [Key]
        public int TournamentId { get; set; }

        [Required]
        [StringLength(100)]
        public string TournamentName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Location { get; set; } = string.Empty;

        [Required]
        public DateTime TournamentDate { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        public int CreatedByAdminId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}