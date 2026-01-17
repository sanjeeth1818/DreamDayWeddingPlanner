using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace DreamDayWeddingPlanner.Models
{
    public class Service
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Type { get; set; } // e.g., "Hall", "Catering", "Photography"

        [Required]
        public string Name { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public bool IsAvailable { get; set; } = true;

        [Required]
        public string VendorId { get; set; }
        [ForeignKey("VendorId")]
        public User Vendor { get; set; }

        public ICollection<ServiceAttribute> ServiceAttributes { get; set; } = new List<ServiceAttribute>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
} 