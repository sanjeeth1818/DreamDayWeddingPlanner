using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace DreamDayWeddingPlanner.Models
{
    public class PlannerWedding
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public DateTime WeddingDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Budget { get; set; }

        [Required]
        public string CoupleName { get; set; }

        [Required]
        public string CoupleEmail { get; set; }

        [Required]
        public string CouplePhone { get; set; }

        [Required]
        public string Venue { get; set; }

        [Required]
        public int GuestCount { get; set; }

        [Required]
        public string Status { get; set; } = "Active";

        [Required]
        public string PlannerId { get; set; }
        [ForeignKey("PlannerId")]
        public virtual User Planner { get; set; }

        public virtual ICollection<PlannerChecklist> Checklists { get; set; } = new List<PlannerChecklist>();
        public virtual ICollection<PlannerGuestList> GuestLists { get; set; } = new List<PlannerGuestList>();
        public virtual ICollection<PlannerTimelineEvent> TimelineEvents { get; set; } = new List<PlannerTimelineEvent>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
} 