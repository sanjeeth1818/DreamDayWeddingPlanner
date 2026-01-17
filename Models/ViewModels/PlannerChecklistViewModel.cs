using System.ComponentModel.DataAnnotations;

namespace DreamDayWeddingPlanner.Models.ViewModels
{
    public class PlannerChecklistViewModel
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Required]
        public string Priority { get; set; }

        [DataType(DataType.Currency)]
        public decimal Cost { get; set; }

        [Required]
        public int PlannerWeddingId { get; set; }

        public int Id { get; set; }
    }
} 