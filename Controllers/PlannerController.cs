using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DreamDayWeddingPlanner.Models;
using DreamDayWeddingPlanner.Models.ViewModels;
using System.Security.Claims;
using DreamDayWeddingPlanner.Data;

namespace DreamDayWeddingPlanner.Controllers
{
    [Authorize(Roles = "Planner")]
    public class PlannerController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly ApplicationDbContext _context;

        public PlannerController(UserManager<User> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var weddings = await _context.PlannerWeddings
                .Include(w => w.Checklists)
                .Include(w => w.GuestLists)
                .Where(w => w.PlannerId == userId)
                .ToListAsync();

            var today = DateTime.Today;
            var upcomingWeddings = weddings
                .Where(w => w.WeddingDate >= today)
                .OrderBy(w => w.WeddingDate)
                .Take(5)
                .Select(w => new UpcomingWeddingInfo
                {
                    CoupleName = w.CoupleName,
                    Date = w.WeddingDate,
                    Venue = w.Venue
                }).ToList();

            var viewModel = new PlannerDashboardViewModel
            {
                Weddings = weddings.Select(w => new PlannerDashboardWeddingViewModel
                {
                    Id = w.Id,
                    Title = w.Title,
                    Date = w.WeddingDate,
                    Venue = w.Venue,
                    Budget = w.Budget,
                    GuestCount = w.GuestCount,
                    CoupleName = w.CoupleName,
                    GuestLists = w.GuestLists.ToList(),
                    Checklists = w.Checklists.ToList()
                }).ToList(),
                PopularVenues = await GetPopularVenues(),
                AverageBudget = await GetAverageBudget() ?? 0,
                UpcomingWeddings = upcomingWeddings
            };

            return View(viewModel);
        }

        public IActionResult CreateWedding()
        {
            return View(new PlannerWeddingViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateWedding(PlannerWeddingViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var wedding = new PlannerWedding
                {
                    Title = model.Title,
                    WeddingDate = model.WeddingDate,
                    Venue = model.Venue,
                    Budget = model.Budget,
                    GuestCount = model.GuestCount,
                    CoupleName = model.CoupleName,
                    CoupleEmail = model.CoupleEmail,
                    CouplePhone = model.CouplePhone,
                    PlannerId = userId,
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                };

                _context.PlannerWeddings.Add(wedding);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(ManageWedding), new { id = wedding.Id });
            }

            return View(model);
        }

        public async Task<IActionResult> ManageWedding(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var wedding = await _context.PlannerWeddings
                .Include(w => w.Checklists)
                .Include(w => w.GuestLists)
                .Include(w => w.TimelineEvents)
                .FirstOrDefaultAsync(w => w.Id == id && w.PlannerId == userId);

            if (wedding == null)
            {
                return NotFound();
            }

            var viewModel = new PlannerWeddingManagementViewModel
            {
                Wedding = wedding,
                Checklists = wedding.Checklists,
                GuestLists = wedding.GuestLists,
                TimelineEvents = wedding.TimelineEvents
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddChecklistItem(PlannerChecklistViewModel model)
        {
            if (ModelState.IsValid)
            {
                var checklist = new PlannerChecklist
                {
                    Title = model.Title,
                    Description = model.Description,
                    DueDate = model.DueDate,
                    Priority = model.Priority,
                    Cost = model.Cost,
                    PlannerWeddingId = model.PlannerWeddingId,
                    IsCompleted = false
                };

                _context.PlannerChecklists.Add(checklist);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(ManageWedding), new { id = model.PlannerWeddingId });
            }

            return RedirectToAction(nameof(ManageWedding), new { id = model.PlannerWeddingId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddGuest(PlannerGuestListViewModel model)
        {
            if (ModelState.IsValid)
            {
                var guest = new PlannerGuestList
                {
                    Name = model.Name,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    MealPreference = model.MealPreference,
                    NumberOfGuests = model.NumberOfGuests,
                    IsConfirmed = model.IsConfirmed,
                    PlannerWeddingId = model.PlannerWeddingId
                };

                _context.PlannerGuestLists.Add(guest);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(ManageWedding), new { id = model.PlannerWeddingId });
            }

            return RedirectToAction(nameof(ManageWedding), new { id = model.PlannerWeddingId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTimelineEvent(PlannerTimelineEventViewModel model)
        {
            if (ModelState.IsValid)
            {
                var timelineEvent = new PlannerTimelineEvent
                {
                    Title = model.Title,
                    Description = model.Description,
                    DateTime = model.DateTime,
                    Priority = model.Priority,
                    PlannerWeddingId = model.PlannerWeddingId
                };

                _context.PlannerTimelineEvents.Add(timelineEvent);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(ManageWedding), new { id = model.PlannerWeddingId });
            }

            return RedirectToAction(nameof(ManageWedding), new { id = model.PlannerWeddingId });
        }

        [HttpGet]
        public async Task<IActionResult> EditGuest(int id)
        {
            // TODO: Implement edit guest logic
            return NotFound("Edit guest not implemented yet.");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await _context.PlannerGuestLists.FindAsync(id);
            if (guest == null) return NotFound();
            int weddingId = guest.PlannerWeddingId;
            _context.PlannerGuestLists.Remove(guest);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ManageWedding), new { id = weddingId });
        }

        [HttpGet]
        public async Task<IActionResult> EditChecklist(int id)
        {
            // TODO: Implement edit checklist logic
            return NotFound("Edit checklist not implemented yet.");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteChecklist(int id)
        {
            var item = await _context.PlannerChecklists.FindAsync(id);
            if (item == null) return NotFound();
            int weddingId = item.PlannerWeddingId;
            _context.PlannerChecklists.Remove(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ManageWedding), new { id = weddingId });
        }

        [HttpGet]
        public async Task<IActionResult> EditTimelineEvent(int id)
        {
            // TODO: Implement edit timeline event logic
            return NotFound("Edit timeline event not implemented yet.");
        }

        [HttpGet]
        public async Task<IActionResult> DeleteTimelineEvent(int id)
        {
            var evt = await _context.PlannerTimelineEvents.FindAsync(id);
            if (evt == null) return NotFound();
            int weddingId = evt.PlannerWeddingId;
            _context.PlannerTimelineEvents.Remove(evt);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ManageWedding), new { id = weddingId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateChecklistItem(PlannerChecklistViewModel model)
        {
            if (ModelState.IsValid)
            {
                var checklist = await _context.PlannerChecklists.FindAsync(model.Id);
                if (checklist == null) return NotFound();
                checklist.Title = model.Title;
                checklist.Description = model.Description;
                checklist.DueDate = model.DueDate;
                checklist.Priority = model.Priority;
                checklist.Cost = model.Cost;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(ManageWedding), new { id = checklist.PlannerWeddingId });
            }
            return RedirectToAction(nameof(ManageWedding), new { id = model.PlannerWeddingId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateGuest(PlannerGuestListViewModel model)
        {
            if (ModelState.IsValid)
            {
                var guest = await _context.PlannerGuestLists.FindAsync(model.Id);
                if (guest == null) return NotFound();
                guest.Name = model.Name;
                guest.Email = model.Email;
                guest.PhoneNumber = model.PhoneNumber;
                guest.MealPreference = model.MealPreference;
                guest.NumberOfGuests = model.NumberOfGuests;
                guest.IsConfirmed = model.IsConfirmed;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(ManageWedding), new { id = guest.PlannerWeddingId });
            }
            return RedirectToAction(nameof(ManageWedding), new { id = model.PlannerWeddingId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTimelineEvent(PlannerTimelineEventViewModel model)
        {
            if (ModelState.IsValid)
            {
                var evt = await _context.PlannerTimelineEvents.FindAsync(model.Id);
                if (evt == null) return NotFound();
                evt.Title = model.Title;
                evt.Description = model.Description;
                evt.DateTime = model.DateTime;
                evt.Priority = model.Priority;
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(ManageWedding), new { id = evt.PlannerWeddingId });
            }
            return RedirectToAction(nameof(ManageWedding), new { id = model.PlannerWeddingId });
        }

        [HttpGet]
        public async Task<IActionResult> DeleteWedding(int id)
        {
            var wedding = await _context.PlannerWeddings.FindAsync(id);
            if (wedding == null) return NotFound();
            _context.PlannerWeddings.Remove(wedding);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpGet]
        public IActionResult Profile()
        {
            return View(new PlannerChangePasswordViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(PlannerChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Password changed successfully.";
                return RedirectToAction("Dashboard");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateBudget(int weddingId, decimal newBudget)
        {
            var wedding = await _context.PlannerWeddings.FindAsync(weddingId);
            if (wedding == null) return NotFound();
            wedding.Budget = newBudget;
            wedding.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
  
            return RedirectToAction("ManageWedding", new { id = weddingId });
        }

        private async Task<List<VenueStats>> GetPopularVenues()
        {
            return await _context.PlannerWeddings
                .GroupBy(w => w.Venue)
                .Select(g => new VenueStats { Venue = g.Key, Count = g.Count() })
                .OrderByDescending(v => v.Count)
                .Take(5)
                .ToListAsync();
        }

        private async Task<decimal?> GetAverageBudget()
        {
            if (!await _context.PlannerWeddings.AnyAsync())
            {
                return null;
            }
            return await _context.PlannerWeddings.AverageAsync(w => w.Budget);
        }

        [HttpGet]
        public async Task<IActionResult> VendorView()
        {
            // Get all users with Vendor role
            var vendors = await _context.Users
                .Where(u => u.Role == "Vendor")
                .ToListAsync();

            // Get all services with their vendor and attributes
            var services = await _context.Services
                .Include(s => s.Vendor)
                .Include(s => s.ServiceAttributes)
                .ToListAsync();

            ViewBag.Vendors = vendors;
            ViewBag.Services = services;
            return View();
        }
    }
} 