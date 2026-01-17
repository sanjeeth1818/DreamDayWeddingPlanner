using System.ComponentModel.DataAnnotations;
using DreamDayWeddingPlanner.Models;

namespace DreamDayWeddingPlanner.Models.ViewModels
{
    public class CoupleDashboardViewModel
    {
        public User User { get; set; }
        public Wedding Wedding { get; set; }
        public decimal TotalBudget { get; set; }
        public decimal SpentAmount { get; set; }
        public int RemainingTasks { get; set; }
        public int TotalGuests { get; set; }
        public int ConfirmedGuests { get; set; }
    }

    public class WeddingViewModel
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(200)]
        public string Venue { get; set; }

        [Required]
        [Range(0, double.MaxValue)]
        public decimal Budget { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int GuestCount { get; set; }

        public string CoupleId { get; set; }
        public string CoupleName { get; set; }
    }

    public class ChecklistViewModel
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Required]
        public string Priority { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Cost { get; set; }

        public int Id { get; set; }
    }

    public class GuestListViewModel
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        public string MealPreference { get; set; }
        public bool PlusOne { get; set; }

        public int NumberOfGuests { get; set; } = 1;

        public bool IsConfirmed { get; set; } = false;

        public int Id { get; set; }
    }

    public class BudgetViewModel
    {
        public decimal TotalBudget { get; set; }
        public decimal SpentAmount { get; set; }
        public decimal RemainingBudget { get; set; }
        public List<ExpenseViewModel> Expenses { get; set; }
    }

    public class ExpenseViewModel
    {
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; }
    }

    public class TimelineViewModel
    {
        public DateTime WeddingDate { get; set; }
        public List<TimelineEventViewModel> Events { get; set; }
    }

    public class TimelineEventViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DateTime { get; set; }
        public string Priority { get; set; }
        public int Id { get; set; }
    }

    public class UpcomingWeddingInfo
    {
        public string CoupleName { get; set; }
        public DateTime Date { get; set; }
        public string Venue { get; set; }
    }

    public class PlannerDashboardViewModel
    {
        public List<PlannerDashboardWeddingViewModel> Weddings { get; set; }
        public List<VenueStats> PopularVenues { get; set; }
        public decimal AverageBudget { get; set; }
        public List<UpcomingWeddingInfo> UpcomingWeddings { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public List<User> Users { get; set; }
        public List<User> Vendors { get; set; }
        public List<User> Couples { get; set; }
        public List<User> Planners { get; set; }
        public List<Service> Services { get; set; }
        public int ActiveUsers { get; set; }
        public List<string> SignupChartLabels { get; set; }
        public List<int> SignupChartCounts { get; set; }
        public List<string> SignupRoleChartLabels { get; set; }
        public List<int> SignupRoleChartCouple { get; set; }
        public List<int> SignupRoleChartPlanner { get; set; }
        public List<int> SignupRoleChartVendor { get; set; }
        public List<int> SignupRoleChartAdmin { get; set; }
        public List<string> VendorActivityLabels { get; set; }
        public List<int> VendorActivityCounts { get; set; }
        public List<int> AvailableYears { get; set; }
        public int SelectedYear { get; set; }
    }

    public class PlannerDashboardWeddingViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string Venue { get; set; }
        public decimal Budget { get; set; }
        public int GuestCount { get; set; }
        public string CoupleName { get; set; }
        public List<PlannerGuestList> GuestLists { get; set; }
        public List<PlannerChecklist> Checklists { get; set; }
    }
} 