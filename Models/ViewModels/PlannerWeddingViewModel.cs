using System.ComponentModel.DataAnnotations;

namespace DreamDayWeddingPlanner.Models.ViewModels
{
    public class PlannerWeddingViewModel
    {
        [Required]
        [Display(Name = "Wedding Title")]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Wedding Date")]
        [DataType(DataType.Date)]
        public DateTime WeddingDate { get; set; } = DateTime.Today;

        [Required]
        [Display(Name = "Venue")]
        public string Venue { get; set; }

        [Required]
        [Display(Name = "Budget")]
        [DataType(DataType.Currency)]
        public decimal Budget { get; set; }

        [Required]
        [Display(Name = "Expected Guest Count")]
        public int GuestCount { get; set; }

        [Required]
        [Display(Name = "Couple's Name")]
        public string CoupleName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Couple's Email")]
        public string CoupleEmail { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Couple's Phone")]
        public string CouplePhone { get; set; }
    }
} 