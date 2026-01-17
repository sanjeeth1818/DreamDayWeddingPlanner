using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DreamDayWeddingPlanner.Models;
using DreamDayWeddingPlanner.Models.ViewModels;
using DreamDayWeddingPlanner.Data;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace DreamDayWeddingPlanner.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        public AdminController(ApplicationDbContext context, UserManager<User> userManager, SignInManager<User> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> Index(int? year = null)
        {
            var users = await _context.Users
                .Include(u => u.Weddings)
                .ToListAsync();
            var vendors = await _context.Users
                .Where(u => u.Role == "Vendor")
                .Include(u => u.Weddings)
                .ToListAsync();
            var couples = await _context.Users
                .Where(u => u.Role == "Couple")
                .Include(u => u.Weddings)
                .ToListAsync();
            var planners = await _context.Users
                .Where(u => u.Role == "Planner")
                .Include(u => u.Weddings)
                .ToListAsync();
            var services = await _context.Services.ToListAsync();
            var activeUsers = users.Count(u => u.LockoutEnd == null || u.LockoutEnd <= DateTime.Now);

            // Calculate service count for each vendor
            foreach (var vendor in vendors)
            {
                vendor.ServiceCount = services.Count(s => s.VendorId == vendor.Id);
            }

            // Available years for filtering
            var availableYears = users.Select(u => u.CreatedAt.Year).Distinct().OrderBy(y => y).ToList();
            int selectedYear = year ?? (availableYears.Any() ? availableYears.Max() : DateTime.Now.Year);

            // Group user signups by month for selected year
            var signupGroups = users
                .Where(u => u.CreatedAt.Year == selectedYear)
                .GroupBy(u => u.CreatedAt.Month)
                .OrderBy(g => g.Key)
                .ToList();
            var signupLabels = signupGroups.Select(g => $"{selectedYear}-{g.Key:D2}").ToList();
            var signupCounts = signupGroups.Select(g => g.Count()).ToList();

            // Group user signups by role and month for selected year
            var months = Enumerable.Range(1, 12).ToList();
            var signupRoleLabels = months.Select(m => $"{selectedYear}-{m:D2}").ToList();
            var signupRoleCouple = months.Select(m => users.Count(u => u.CreatedAt.Year == selectedYear && u.CreatedAt.Month == m && u.Role == "Couple")).ToList();
            var signupRolePlanner = months.Select(m => users.Count(u => u.CreatedAt.Year == selectedYear && u.CreatedAt.Month == m && u.Role == "Planner")).ToList();
            var signupRoleVendor = months.Select(m => users.Count(u => u.CreatedAt.Year == selectedYear && u.CreatedAt.Month == m && u.Role == "Vendor")).ToList();
            var signupRoleAdmin = months.Select(m => users.Count(u => u.CreatedAt.Year == selectedYear && u.CreatedAt.Month == m && u.Role == "Admin")).ToList();

            // Vendor activity: number of services per vendor
            var vendorActivityLabels = vendors.Select(v => v.Name + " (" + v.Email + ")").ToList();
            var vendorActivityCounts = vendors.Select(v => services.Count(s => s.VendorId == v.Id)).ToList();

            var viewModel = new AdminDashboardViewModel
            {
                Users = users,
                Vendors = vendors,
                Couples = couples,
                Planners = planners,
                Services = services,
                ActiveUsers = activeUsers,
                SignupChartLabels = signupLabels,
                SignupChartCounts = signupCounts,
                SignupRoleChartLabels = signupRoleLabels,
                SignupRoleChartCouple = signupRoleCouple,
                SignupRoleChartPlanner = signupRolePlanner,
                SignupRoleChartVendor = signupRoleVendor,
                SignupRoleChartAdmin = signupRoleAdmin,
                VendorActivityLabels = vendorActivityLabels,
                VendorActivityCounts = vendorActivityCounts,
                AvailableYears = availableYears,
                SelectedYear = selectedYear
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ActivateUser(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("User ID cannot be empty.");
            }
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            user.LockoutEnd = null;
            await _userManager.UpdateAsync(user);
            TempData["SuccessMessage"] = "User has been activated successfully.";
            return RedirectToAction("ManageUsers");
        }

        [HttpPost]
        public async Task<IActionResult> DeactivateUser(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return BadRequest("User ID cannot be empty.");
            }
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            user.LockoutEnd = DateTime.MaxValue;
            await _userManager.UpdateAsync(user);
            TempData["SuccessMessage"] = "User has been deactivated successfully.";
            return RedirectToAction("ManageUsers");
        }

        [HttpGet]
        public async Task<IActionResult> GenerateReport()
        {
            var users = await _context.Users.ToListAsync();
            var services = await _context.Services.ToListAsync();
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Email,Name,Role,Status");
            foreach (var user in users)
            {
                var status = (user.LockoutEnd == null || user.LockoutEnd <= DateTime.Now) ? "Active" : "Inactive";
                csv.AppendLine($"{user.Email},{user.Name},{user.Role},{status}");
            }
            csv.AppendLine();
            csv.AppendLine($"Total Services:,{services.Count}");
            var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", "system_report.csv");
        }

        public async Task<IActionResult> ManageUsers()
        {
            var users = await _context.Users.ToListAsync();
            var vendors = await _context.Users.Where(u => u.Role == "Vendor").ToListAsync();
            var couples = await _context.Users.Where(u => u.Role == "Couple").ToListAsync();
            var planners = await _context.Users.Where(u => u.Role == "Planner").ToListAsync();
            var services = await _context.Services.ToListAsync();
            var activeUsers = users.Count(u => u.LockoutEnd == null || u.LockoutEnd <= DateTime.Now);
            var viewModel = new AdminDashboardViewModel
            {
                Users = users,
                Vendors = vendors,
                Couples = couples,
                Planners = planners,
                Services = services,
                ActiveUsers = activeUsers
            };
            return View(viewModel);
        }

        public async Task<IActionResult> Reports()
        {
            var users = await _context.Users.ToListAsync();
            var vendors = await _context.Users.Where(u => u.Role == "Vendor").ToListAsync();
            var couples = await _context.Users.Where(u => u.Role == "Couple").ToListAsync();
            var planners = await _context.Users.Where(u => u.Role == "Planner").ToListAsync();
            var services = await _context.Services.ToListAsync();
            var activeUsers = users.Count(u => u.LockoutEnd == null || u.LockoutEnd <= DateTime.Now);
            var viewModel = new AdminDashboardViewModel
            {
                Users = users,
                Vendors = vendors,
                Couples = couples,
                Planners = planners,
                Services = services,
                ActiveUsers = activeUsers
            };
            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> GenerateVendorReport()
        {
            var vendors = await _context.Users.Where(u => u.Role == "Vendor").ToListAsync();
            var services = await _context.Services.Include(s => s.Vendor).ToListAsync();
            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Vendor Name,Vendor Email,Service Title,Service Description");
            foreach (var vendor in vendors)
            {
                var vendorServices = services.Where(s => s.VendorId == vendor.Id).ToList();
                if (vendorServices.Count == 0)
                {
                    csv.AppendLine($"{vendor.Name},{vendor.Email},,");
                }
                else
                {
                    foreach (var service in vendorServices)
                    {
                        csv.AppendLine($"{vendor.Name},{vendor.Email},{service.Name},{service.Type}");
                    }
                }
            }
            var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", "vendor_service_report.csv");
        }

        [HttpGet]
        public async Task<IActionResult> WeddingReport(DateTime? from, DateTime? to, string type = "all")
        {
            var results = new List<object>();

            if (type == "all" || type == "couple")
            {
                var weddings = await _context.Weddings
                    .Include(w => w.Couple)
                    .Where(w => w.Status == "Active")
                    .ToListAsync();

                if (from.HasValue)
                    weddings = weddings.Where(w => w.WeddingDate.Date >= from.Value.Date).ToList();
                if (to.HasValue)
                    weddings = weddings.Where(w => w.WeddingDate.Date <= to.Value.Date).ToList();

                results.AddRange(weddings);
            }

            if (type == "all" || type == "planner")
            {
                var plannerWeddings = await _context.PlannerWeddings
                    .Where(w => w.Status == "Active")
                    .ToListAsync();

            if (from.HasValue)
                    plannerWeddings = plannerWeddings.Where(w => w.WeddingDate.Date >= from.Value.Date).ToList();
            if (to.HasValue)
                    plannerWeddings = plannerWeddings.Where(w => w.WeddingDate.Date <= to.Value.Date).ToList();

                results.AddRange(plannerWeddings);
            }

            ViewBag.WeddingReportResults = results;
            ViewBag.WeddingReportMessage = $"Found {results.Count} weddings.";
            return View("Reports", await GetAdminDashboardViewModelAsync());
        }

        [HttpGet]
        public async Task<IActionResult> UserReport(DateTime? from, DateTime? to, string role = "all")
        {
            var users = await _context.Users.ToListAsync();
            
            if (from.HasValue)
                users = users.Where(u => u.CreatedAt.Date >= from.Value.Date).ToList();
            if (to.HasValue)
                users = users.Where(u => u.CreatedAt.Date <= to.Value.Date).ToList();
            if (role != "all")
                users = users.Where(u => u.Role.ToLower() == role.ToLower()).ToList();

            ViewBag.UserReportResults = users;
            ViewBag.UserReportMessage = $"Found {users.Count} users.";
            return View("Reports", await GetAdminDashboardViewModelAsync());
        }

        [HttpGet]
        public async Task<IActionResult> ExportWeddingReportCsv(DateTime? from, DateTime? to, string type = "all")
        {
            var results = new List<object>();

            if (type == "all" || type == "couple")
            {
                var weddings = await _context.Weddings
                    .Include(w => w.Couple)
                    .Where(w => w.Status == "Active")
                    .ToListAsync();

                if (from.HasValue)
                    weddings = weddings.Where(w => w.WeddingDate.Date >= from.Value.Date).ToList();
                if (to.HasValue)
                    weddings = weddings.Where(w => w.WeddingDate.Date <= to.Value.Date).ToList();

                results.AddRange(weddings);
            }

            if (type == "all" || type == "planner")
            {
                var plannerWeddings = await _context.PlannerWeddings
                    .Where(w => w.Status == "Active")
                    .ToListAsync();

            if (from.HasValue)
                    plannerWeddings = plannerWeddings.Where(w => w.WeddingDate.Date >= from.Value.Date).ToList();
            if (to.HasValue)
                    plannerWeddings = plannerWeddings.Where(w => w.WeddingDate.Date <= to.Value.Date).ToList();

                results.AddRange(plannerWeddings);
            }

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Title,Date,Venue,Budget,Type,Couple,Email,Phone,GuestCount");
            foreach (var wedding in results)
            {
                string title, date, venue, budget, weddingType, coupleName, email, phone, guestCount;
                if (wedding is PlannerWedding pw)
                {
                    title = pw.Title;
                    date = pw.WeddingDate.ToString("yyyy-MM-dd");
                    venue = pw.Venue;
                    budget = pw.Budget.ToString();
                    weddingType = "Planner";
                    coupleName = pw.CoupleName;
                    email = pw.CoupleEmail;
                    phone = pw.CouplePhone;
                    guestCount = pw.GuestCount.ToString();
                }
                else if (wedding is Wedding w)
                {
                    title = w.Title;
                    date = w.WeddingDate.ToString("yyyy-MM-dd");
                    venue = w.Venue;
                    budget = w.Budget.ToString();
                    weddingType = "Couple";
                    coupleName = w.Couple?.Name ?? "N/A";
                    email = w.Couple?.Email ?? "N/A";
                    phone = w.Couple?.PhoneNumber ?? "N/A";
                    guestCount = w.GuestCount.ToString();
                }
                else
                {
                    continue;
                }

                // Escape special characters in CSV
                title = $"\"{title.Replace("\"", "\"\"")}\"";
                venue = $"\"{venue.Replace("\"", "\"\"")}\"";
                coupleName = $"\"{coupleName.Replace("\"", "\"\"")}\"";
                email = $"\"{email.Replace("\"", "\"\"")}\"";
                phone = $"\"{phone.Replace("\"", "\"\"")}\"";
                
                csv.AppendLine($"{title},{date},{venue},{budget},{weddingType},{coupleName},{email},{phone},{guestCount}");
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", "wedding_report.csv");
        }

        [HttpGet]
        public async Task<IActionResult> ExportUserReportCsv(DateTime? from, DateTime? to, string role = "all")
        {
            var users = await _context.Users.ToListAsync();
            
            if (from.HasValue)
                users = users.Where(u => u.CreatedAt.Date >= from.Value.Date).ToList();
            if (to.HasValue)
                users = users.Where(u => u.CreatedAt.Date <= to.Value.Date).ToList();
            if (role != "all")
                users = users.Where(u => u.Role.ToLower() == role.ToLower()).ToList();

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Name,Email,Role,Status,Registered Date");
            foreach (var user in users)
            {
                var status = (user.LockoutEnd == null || user.LockoutEnd <= DateTime.Now) ? "Active" : "Inactive";
                
                // Escape special characters in CSV
                var name = $"\"{user.Name.Replace("\"", "\"\"")}\"";
                var email = $"\"{user.Email.Replace("\"", "\"\"")}\"";
                
                csv.AppendLine($"{name},{email},{user.Role},{status},{user.CreatedAt:yyyy-MM-dd}");
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", "user_report.csv");
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public IActionResult Profile()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(AdminProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound();
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["SuccessMessage"] = "Your password has been changed successfully.";
                return RedirectToAction(nameof(Profile));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        private async Task<AdminDashboardViewModel> GetAdminDashboardViewModelAsync()
        {
            var users = await _context.Users.ToListAsync();
            var vendors = await _context.Users.Where(u => u.Role == "Vendor").ToListAsync();
            var couples = await _context.Users.Where(u => u.Role == "Couple").ToListAsync();
            var planners = await _context.Users.Where(u => u.Role == "Planner").ToListAsync();
            var services = await _context.Services.ToListAsync();
            var activeUsers = users.Count(u => u.LockoutEnd == null || u.LockoutEnd <= DateTime.Now);
            return new AdminDashboardViewModel
            {
                Users = users,
                Vendors = vendors,
                Couples = couples,
                Planners = planners,
                Services = services,
                ActiveUsers = activeUsers
            };
        }
    }
} 