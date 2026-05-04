using System.ComponentModel.DataAnnotations;

namespace SecureSoccerTournamentSystem.Models
{
    public class Registration
    {
        [Key]
        public int RegistrationId { get; set; }

        [Required]
        public int TeamId { get; set; }

        [Required]
        public int TournamentId { get; set; }

        [Required]
        [StringLength(255)]
        public string DocumentFileName { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string DocumentPath { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime SubmittedAt { get; set; } = DateTime.Now;
    }
}