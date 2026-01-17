using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace DreamDayWeddingPlanner.Models
{
    public class Wedding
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
        public string CoupleId { get; set; }
        [ForeignKey("CoupleId")]
        public virtual User Couple { get; set; }

        public string? PlannerId { get; set; }
        [ForeignKey("PlannerId")]
        public virtual User? Planner { get; set; }

        [Required]
        public string Venue { get; set; }

        [Required]
        public string Status { get; set; } = "Active";

        [Required]
        public int GuestCount { get; set; }

        public virtual ICollection<Checklist> Checklists { get; set; } = new List<Checklist>();
        public virtual ICollection<GuestList> GuestLists { get; set; } = new List<GuestList>();
        public virtual ICollection<TimelineEvent> TimelineEvents { get; set; } = new List<TimelineEvent>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        [NotMapped]
        public DateTime Date
        {
            get => WeddingDate;
            set => WeddingDate = value;
        }
    }
} 