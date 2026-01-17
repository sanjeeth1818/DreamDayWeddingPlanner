using System.ComponentModel.DataAnnotations;

namespace DreamDayWeddingPlanner.Models.ViewModels
{
    public class PlannerTimelineEventViewModel
    {
        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime DateTime { get; set; }

        [Required]
        public string Priority { get; set; }

        [Required]
        public int PlannerWeddingId { get; set; }

        public int Id { get; set; }
    }
} 