using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DreamDayWeddingPlanner.Models
{
    public class GuestList
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public int NumberOfGuests { get; set; } = 1;

        [Required]
        public bool HasRSVPed { get; set; } = false;

        public string? DietaryRestrictions { get; set; }

        [Required]
        public int WeddingId { get; set; }
        [ForeignKey("WeddingId")]
        public Wedding Wedding { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public bool IsConfirmed { get; set; } = false;
        public string MealPreference { get; set; }
        public bool PlusOne { get; set; } = false;
    }
} 