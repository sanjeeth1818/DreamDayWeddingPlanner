using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DreamDayWeddingPlanner.Models
{
    public class PlannerTimelineEvent
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime DateTime { get; set; }

        [Required]
        public string Priority { get; set; }

        [Required]
        public int PlannerWeddingId { get; set; }
        [ForeignKey("PlannerWeddingId")]
        public virtual PlannerWedding PlannerWedding { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
} 