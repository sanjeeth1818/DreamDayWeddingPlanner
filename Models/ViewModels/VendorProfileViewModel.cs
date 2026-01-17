using System.ComponentModel.DataAnnotations;

namespace DreamDayWeddingPlanner.Models.ViewModels
{
    public class VendorProfileViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be 10 digits")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters")]
        public string Description { get; set; }

        [Url(ErrorMessage = "Invalid website URL")]
        [Display(Name = "Website")]
        public string WebsiteUrl { get; set; }

        [RegularExpression(@"^[A-Za-z0-9]{5,}$", ErrorMessage = "Business license must be at least 5 alphanumeric characters")]
        [Display(Name = "Business License")]
        public string BusinessLicense { get; set; }
    }
} 