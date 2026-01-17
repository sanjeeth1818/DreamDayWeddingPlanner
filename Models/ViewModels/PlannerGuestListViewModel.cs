using System.ComponentModel.DataAnnotations;

namespace DreamDayWeddingPlanner.Models.ViewModels
{
    public class PlannerGuestListViewModel
    {
        [Required]
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        public string MealPreference { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Number of guests must be at least 1")]
        public int NumberOfGuests { get; set; }

        public bool IsConfirmed { get; set; }

        [Required]
        public int PlannerWeddingId { get; set; }

        public int Id { get; set; }
    }
} 