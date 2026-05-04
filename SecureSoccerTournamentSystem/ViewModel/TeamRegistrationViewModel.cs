using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SecureSoccerTournamentSystem.ViewModels
{
    public class TeamRegistrationViewModel
    {
        [Required]
        [StringLength(100)]
        public string TeamName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string CoachName { get; set; } = string.Empty;

        [Required]
        public int TournamentId { get; set; }

        [Required]
        public IFormFile? DocumentFile { get; set; }

        public List<SelectListItem> TournamentOptions { get; set; } = new();
    }
}