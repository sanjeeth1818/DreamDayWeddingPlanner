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
    [Authorize(Roles = "Couple")]
    public class CoupleController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly ApplicationDbContext _context;

        public CoupleController(UserManager<User> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            
            if (user == null)
            {
                return NotFound();
            }

            // Get active wedding
            var wedding = await _context.Weddings
                .Include(w => w.Checklists)
                .Include(w => w.GuestLists)
                .FirstOrDefaultAsync(w => w.CoupleId == userId && w.Status == "Active");

            var viewModel = new CoupleDashboardViewModel
            {
                User = user,
                Wedding = wedding,
                TotalBudget = wedding?.Budget ?? 0,
                SpentAmount = wedding?.Checklists?.Sum(c => c.Cost) ?? 0,
                RemainingTasks = wedding?.Checklists?.Count(c => !c.IsCompleted) ?? 0,
                TotalGuests = wedding?.GuestLists?.Sum(g => g.NumberOfGuests) ?? 0,
                ConfirmedGuests = wedding?.GuestLists?.Where(g => g.IsConfirmed).Sum(g => g.NumberOfGuests) ?? 0
            };

            return View(viewModel);
        }

        public async Task<IActionResult> CreateWedding()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            
            if (user == null)
            {
                return NotFound();
            }

            var viewModel = new WeddingViewModel
            {
                CoupleId = userId,
                CoupleName = user.Name
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateWedding(WeddingViewModel model)
        {
            if (ModelState.IsValid)
            {
                var wedding = new Wedding
                {
                    Title = model.Title,
                    Date = model.Date,
                    Venue = model.Venue,
                    Budget = model.Budget,
                    GuestCount = model.GuestCount,
                    CoupleId = model.CoupleId,
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                };

                _context.Weddings.Add(wedding);
                await _context.SaveChangesAsync();

                // Create default checklist items
                var weddingDate = model.Date;
                DateTime SafeAddMonths(DateTime date, int months)
                {
                    try { return date.AddMonths(months); }
                    catch { return DateTime.Today; }
                }
                var defaultChecklist = new List<Checklist>
                {
                    new Checklist { Title = "Book Venue", Description = "Reserve wedding venue", DueDate = SafeAddMonths(weddingDate, -6), Priority = "High", WeddingId = wedding.Id },
                    new Checklist { Title = "Choose Caterer", Description = "Select and book catering service", DueDate = SafeAddMonths(weddingDate, -4), Priority = "High", WeddingId = wedding.Id },
                    new Checklist { Title = "Book Photographer", Description = "Hire wedding photographer", DueDate = SafeAddMonths(weddingDate, -3), Priority = "Medium", WeddingId = wedding.Id },
                    new Checklist { Title = "Send Invitations", Description = "Send out wedding invitations", DueDate = SafeAddMonths(weddingDate, -2), Priority = "High", WeddingId = wedding.Id }
                };

                _context.Checklists.AddRange(defaultChecklist);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Dashboard));
            }

            return View(model);
        }

        public async Task<IActionResult> Checklist()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var wedding = await _context.Weddings
                .Include(w => w.Checklists)
                .FirstOrDefaultAsync(w => w.CoupleId == userId && w.Status == "Active");

            if (wedding == null)
            {
                return RedirectToAction(nameof(CreateWedding));
            }

            return View(wedding.Checklists);
        }

        [HttpPost]
        public async Task<IActionResult> AddChecklistItem(ChecklistViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var wedding = await _context.Weddings
                    .FirstOrDefaultAsync(w => w.CoupleId == userId && w.Status == "Active");

                if (wedding == null)
                {
                    return NotFound();
                }

                var checklist = new Checklist
                {
                    Title = model.Title,
                    Description = model.Description,
                    DueDate = model.DueDate,
                    Priority = model.Priority,
                    Cost = model.Cost,
                    WeddingId = wedding.Id,
                    IsCompleted = false
                };

                _context.Checklists.Add(checklist);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Checklist));
            }

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleChecklistItem(int id)
        {
            var checklist = await _context.Checklists.FindAsync(id);
            if (checklist == null)
            {
                return NotFound();
            }

            checklist.IsCompleted = !checklist.IsCompleted;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Checklist));
        }

        public async Task<IActionResult> GuestList()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var wedding = await _context.Weddings
                .Include(w => w.GuestLists)
                .FirstOrDefaultAsync(w => w.CoupleId == userId && w.Status == "Active");

            if (wedding == null)
            {
                return RedirectToAction(nameof(CreateWedding));
            }

            return View(wedding.GuestLists);
        }

        [HttpPost]
        public async Task<IActionResult> AddGuest(GuestListViewModel model)
        {
            // Convert IsConfirmed from string to bool if needed
            if (Request.Form.ContainsKey("IsConfirmed"))
            {
                var isConfirmedStr = Request.Form["IsConfirmed"].ToString();
                model.IsConfirmed = isConfirmedStr == "true";
            }
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var wedding = await _context.Weddings
                    .FirstOrDefaultAsync(w => w.CoupleId == userId && w.Status == "Active");

                if (wedding == null)
                {
                    if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                        return Json(new { success = false, error = "Wedding not found." });
                    return NotFound();
                }

                var guest = new GuestList
                {
                    Name = model.Name,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    IsConfirmed = model.IsConfirmed,
                    MealPreference = model.MealPreference,
                    NumberOfGuests = model.NumberOfGuests,
                    WeddingId = wedding.Id
                };

                _context.GuestLists.Add(guest);
                await _context.SaveChangesAsync();

                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = true });

                return RedirectToAction(nameof(GuestList));
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });

            // If invalid, reload the guest list and return the main view
            var userIdInvalid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var weddingInvalid = await _context.Weddings
                .Include(w => w.GuestLists)
                .FirstOrDefaultAsync(w => w.CoupleId == userIdInvalid && w.Status == "Active");

            return View("GuestList", weddingInvalid?.GuestLists ?? new List<GuestList>());
        }

        [HttpPost]
        public async Task<IActionResult> UpdateGuestStatus(int id, bool isConfirmed)
        {
            var guest = await _context.GuestLists.FindAsync(id);
            if (guest == null)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                    return Json(new { success = false, error = "Guest not found." });
                return NotFound();
            }

            guest.IsConfirmed = isConfirmed;
            await _context.SaveChangesAsync();

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return Json(new { success = true });

            return RedirectToAction(nameof(GuestList));
        }

        public async Task<IActionResult> Budget()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var wedding = await _context.Weddings
                .Include(w => w.Checklists)
                .FirstOrDefaultAsync(w => w.CoupleId == userId && w.Status == "Active");

            if (wedding == null)
            {
                return RedirectToAction(nameof(CreateWedding));
            }

            var viewModel = new BudgetViewModel
            {
                TotalBudget = wedding.Budget,
                SpentAmount = wedding.Checklists.Sum(c => c.Cost),
                RemainingBudget = wedding.Budget - wedding.Checklists.Sum(c => c.Cost),
                Expenses = wedding.Checklists
                    .Select(c => new ExpenseViewModel
                    {
                        Title = c.Title,
                        Amount = c.Cost,
                        Date = c.DueDate,
                        Category = c.Priority
                    })
                    .ToList()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Timeline()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var wedding = await _context.Weddings
                .Include(w => w.TimelineEvents)
                .FirstOrDefaultAsync(w => w.CoupleId == userId && w.Status == "Active");

            if (wedding == null)
            {
                return RedirectToAction(nameof(CreateWedding));
            }

            var viewModel = new TimelineViewModel
            {
                WeddingDate = wedding.Date,
                Events = wedding.TimelineEvents
                    .Select(e => new TimelineEventViewModel
                    {
                        Id = e.Id,
                        Title = e.Title,
                        Description = e.Description,
                        DateTime = e.DateTime,
                        Priority = e.Priority
                    })
                    .OrderBy(e => e.DateTime)
                    .ToList()
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult EditChecklistItem(int id)
        {
            var checklist = _context.Checklists.FirstOrDefault(c => c.Id == id);
            if (checklist == null) return NotFound();
            var model = new ChecklistViewModel
            {
                Id = checklist.Id,
                Title = checklist.Title,
                Description = checklist.Description,
                DueDate = checklist.DueDate,
                Priority = checklist.Priority,
                Cost = checklist.Cost
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditChecklistItem(ChecklistViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            var checklist = _context.Checklists.FirstOrDefault(c => c.Id == model.Id);
            if (checklist == null) return NotFound();
            checklist.Title = model.Title;
            checklist.Description = model.Description;
            checklist.DueDate = model.DueDate;
            checklist.Priority = model.Priority;
            checklist.Cost = model.Cost;
            _context.SaveChanges();
            return RedirectToAction("Checklist");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGuest(int id)
        {
            var guest = await _context.GuestLists.FindAsync(id);
            if (guest == null)
                return NotFound();
            _context.GuestLists.Remove(guest);
            await _context.SaveChangesAsync();
            return RedirectToAction("GuestList");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGuest(GuestListViewModel model)
        {
            // Convert IsConfirmed from string to bool if needed
            if (Request.Form.ContainsKey("IsConfirmed"))
            {
                var isConfirmedStr = Request.Form["IsConfirmed"].ToString();
                model.IsConfirmed = isConfirmedStr == "true";
            }
            if (!ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var wedding = await _context.Weddings
                    .Include(w => w.GuestLists)
                    .FirstOrDefaultAsync(w => w.CoupleId == userId && w.Status == "Active");
                return View("GuestList", wedding?.GuestLists ?? new List<GuestList>());
            }
            var guest = await _context.GuestLists.FindAsync(model.Id);
            if (guest == null)
                return NotFound();
            guest.Name = model.Name;
            guest.Email = model.Email;
            guest.PhoneNumber = model.PhoneNumber;
            guest.MealPreference = model.MealPreference;
            guest.NumberOfGuests = model.NumberOfGuests;
            guest.IsConfirmed = model.IsConfirmed;
            await _context.SaveChangesAsync();
            return RedirectToAction("GuestList");
        }

        [HttpPost]
        public async Task<IActionResult> AddEvent(TimelineEventViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var wedding = await _context.Weddings
                    .FirstOrDefaultAsync(w => w.CoupleId == userId && w.Status == "Active");

                if (wedding == null)
                    return NotFound();

                var evt = new Checklist
                {
                    Title = model.Title,
                    Description = model.Description,
                    DueDate = model.DateTime,
                    Priority = model.Priority,
                    WeddingId = wedding.Id
                };

                _context.Checklists.Add(evt);
                await _context.SaveChangesAsync();

                return RedirectToAction("Timeline");
            }

            // If invalid, reload the timeline view
            return RedirectToAction("Timeline");
        }

        [HttpGet]
        public async Task<IActionResult> GetEvent(int id)
        {
            var evt = await _context.Checklists.FindAsync(id);
            if (evt == null)
                return NotFound();

            return Json(new {
                id = evt.Id,
                title = evt.Title,
                description = evt.Description,
                dateTime = evt.DueDate.ToString("yyyy-MM-ddTHH:mm"),
                priority = evt.Priority
            });
        }

        [HttpPost]
        public async Task<IActionResult> EditEvent(TimelineEventViewModel model)
        {
            if (ModelState.IsValid)
            {
                var evt = await _context.Checklists.FindAsync(model.Id);
                if (evt == null)
                    return NotFound();

                evt.Title = model.Title;
                evt.Description = model.Description;
                evt.DueDate = model.DateTime;
                evt.Priority = model.Priority;

                await _context.SaveChangesAsync();
                return RedirectToAction("Timeline");
            }
            return RedirectToAction("Timeline");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var evt = await _context.Checklists.FindAsync(id);
            if (evt == null)
                return NotFound();

            _context.Checklists.Remove(evt);
            await _context.SaveChangesAsync();
            return RedirectToAction("Timeline");
        }

        [HttpPost]
        public async Task<IActionResult> CreateTimelineEvent([FromBody] TimelineEventViewModel model)
        {
            try
            {
                var timelineEvent = new TimelineEvent
                {
                    Title = model.Title,
                    Description = model.Description,
                    DateTime = model.DateTime,
                    Priority = model.Priority,
                    WeddingId = GetCurrentWeddingId()
                };

                _context.TimelineEvents.Add(timelineEvent);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTimelineEvent(int id)
        {
            try
            {
                var timelineEvent = await _context.TimelineEvents
                    .FirstOrDefaultAsync(e => e.Id == id && e.WeddingId == GetCurrentWeddingId());

                if (timelineEvent == null)
                    return Json(new { success = false, message = "Event not found" });

                return Json(new
                {
                    id = timelineEvent.Id,
                    title = timelineEvent.Title,
                    description = timelineEvent.Description,
                    dateTime = timelineEvent.DateTime,
                    priority = timelineEvent.Priority
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateTimelineEvent([FromBody] TimelineEventViewModel model)
        {
            try
            {
                var timelineEvent = await _context.TimelineEvents
                    .FirstOrDefaultAsync(e => e.Id == model.Id && e.WeddingId == GetCurrentWeddingId());

                if (timelineEvent == null)
                    return Json(new { success = false, message = "Event not found" });

                timelineEvent.Title = model.Title;
                timelineEvent.Description = model.Description;
                timelineEvent.DateTime = model.DateTime;
                timelineEvent.Priority = model.Priority;
                timelineEvent.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTimelineEvent(int id)
        {
            try
            {
                var timelineEvent = await _context.TimelineEvents
                    .FirstOrDefaultAsync(e => e.Id == id && e.WeddingId == GetCurrentWeddingId());

                if (timelineEvent == null)
                    return Json(new { success = false, message = "Event not found" });

                _context.TimelineEvents.Remove(timelineEvent);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteChecklistItem(int id)
        {
            var item = await _context.Checklists.FindAsync(id);
            if (item == null)
                return NotFound();
            _context.Checklists.Remove(item);
            await _context.SaveChangesAsync();
            return RedirectToAction("Checklist");
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();
            var model = new CoupleProfileViewModel { Name = user.Name };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(CoupleProfileViewModel model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            // Update name
            user.Name = model.Name;
            var nameResult = await _userManager.UpdateAsync(user);
            if (!nameResult.Succeeded)
            {
                foreach (var error in nameResult.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            // Change password if fields are filled
            if (!string.IsNullOrEmpty(model.CurrentPassword) && !string.IsNullOrEmpty(model.NewPassword))
            {
                var passResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (!passResult.Succeeded)
                {
                    foreach (var error in passResult.Errors)
                        ModelState.AddModelError(string.Empty, error.Description);
                    return View(model);
                }
            }

            TempData["SuccessMessage"] = "Profile updated successfully.";
            return RedirectToAction("Profile");
        }

        private int GetCurrentWeddingId()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var wedding = _context.Weddings.FirstOrDefault(w => w.CoupleId == userId);
            return wedding?.Id ?? 0;
        }
    }
} 