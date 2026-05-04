using System.ComponentModel.DataAnnotations;

namespace SecureSoccerTournamentSystem.Models
{
    public class Team
    {
        [Key]
        public int TeamId { get; set; }

        [Required]
        [StringLength(100)]
        public string TeamName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string CoachName { get; set; } = string.Empty;

        [Required]
        public int ManagerUserId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}