using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DreamDayWeddingPlanner.Models
{
    public class PlannerGuestList
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public string MealPreference { get; set; }

        [Required]
        public int NumberOfGuests { get; set; }

        public bool IsConfirmed { get; set; }

        [Required]
        public int PlannerWeddingId { get; set; }
        [ForeignKey("PlannerWeddingId")]
        public virtual PlannerWedding PlannerWedding { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
} 