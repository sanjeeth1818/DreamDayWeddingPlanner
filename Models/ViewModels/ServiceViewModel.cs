using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DreamDayWeddingPlanner.Models.ViewModels
{
    public class ServiceViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Type { get; set; }

        [Required]
        public decimal Price { get; set; }

        public bool IsAvailable { get; set; } = true;

        public List<ServiceAttributeViewModel> Attributes { get; set; } = new List<ServiceAttributeViewModel>();
    }

    public class ServiceAttributeViewModel
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }
} 