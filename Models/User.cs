using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace DreamDayWeddingPlanner.Models
{
    public class User : IdentityUser
    {
        [Required]
        public string Role { get; set; } // "Couple", "Planner", "Vendor", "Admin"

        [Required]
        public string Name { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        [NotMapped]
        public int ServiceCount { get; set; }

        // Navigation properties
        public virtual ICollection<Wedding> Weddings { get; set; } = new List<Wedding>();
    }
} 