using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DreamDayWeddingPlanner.Models;
using DreamDayWeddingPlanner.Models.ViewModels;
using DreamDayWeddingPlanner.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace DreamDayWeddingPlanner.Controllers
{
    [Authorize(Roles = "Vendor")]
    public class VendorController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly ApplicationDbContext _context;

        public VendorController(UserManager<User> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(user);
        }

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);
            var model = new VendorProfileViewModel
            {
                Name = user.Name,
                Email = user.Email
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditProfile(VendorProfileViewModel model)
        {
            if (string.IsNullOrEmpty(model.Name) || string.IsNullOrEmpty(model.Email))
            {
                ModelState.AddModelError(string.Empty, "Name and email are required.");
                return View(model);
            }
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                user.Name = model.Name;
                user.Email = model.Email;
                await _userManager.UpdateAsync(user);
                return RedirectToAction("Dashboard");
            }
            return View(model);
        }

        public async Task<IActionResult> MyServices()
        {
            var user = await _userManager.GetUserAsync(User);
            var services = await _context.Services.Include(s => s.ServiceAttributes).Where(s => s.VendorId == user.Id).ToListAsync();
            return View(services);
        }

        [HttpGet]
        public IActionResult AddService()
        {
            return View(new ServiceViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> AddService(ServiceViewModel model)
        {
            if (string.IsNullOrEmpty(model.Name) || string.IsNullOrEmpty(model.Type))
            {
                ModelState.AddModelError(string.Empty, "Service name and type are required.");
                return View(model);
            }
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                var service = new Service
                {
                    Name = model.Name,
                    Type = model.Type,
                    Price = model.Price,
                    IsAvailable = model.IsAvailable,
                    VendorId = user.Id,
                    CreatedAt = System.DateTime.UtcNow
                };
                _context.Services.Add(service);
                await _context.SaveChangesAsync();
                // Add attributes
                if (model.Attributes != null)
                {
                    foreach (var attr in model.Attributes)
                    {
                        _context.ServiceAttributes.Add(new ServiceAttribute
                        {
                            Name = attr.Name,
                            Value = attr.Value,
                            ServiceId = service.Id
                        });
                    }
                    await _context.SaveChangesAsync();
                }
                return RedirectToAction("MyServices");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditService(int id)
        {
            var service = await _context.Services.Include(s => s.ServiceAttributes).FirstOrDefaultAsync(s => s.Id == id);
            if (service == null) return NotFound();
            var model = new ServiceViewModel
            {
                Id = service.Id,
                Name = service.Name,
                Type = service.Type,
                Price = service.Price,
                IsAvailable = service.IsAvailable,
                Attributes = service.ServiceAttributes.Select(a => new ServiceAttributeViewModel { Name = a.Name, Value = a.Value }).ToList()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditService(ServiceViewModel model)
        {
            if (string.IsNullOrEmpty(model.Name) || string.IsNullOrEmpty(model.Type))
            {
                ModelState.AddModelError(string.Empty, "Service name and type are required.");
                return View(model);
            }
            if (ModelState.IsValid)
            {
                var service = await _context.Services.Include(s => s.ServiceAttributes).FirstOrDefaultAsync(s => s.Id == model.Id);
                if (service == null) return NotFound();
                service.Name = model.Name;
                service.Type = model.Type;
                service.Price = model.Price;
                service.IsAvailable = model.IsAvailable;
                // Update attributes
                _context.ServiceAttributes.RemoveRange(service.ServiceAttributes);
                if (model.Attributes != null)
                {
                    foreach (var attr in model.Attributes)
                    {
                        _context.ServiceAttributes.Add(new ServiceAttribute
                        {
                            Name = attr.Name,
                            Value = attr.Value,
                            ServiceId = service.Id
                        });
                    }
                }
                await _context.SaveChangesAsync();
                return RedirectToAction("MyServices");
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteService(int id)
        {
            var service = await _context.Services.Include(s => s.ServiceAttributes).FirstOrDefaultAsync(s => s.Id == id);
            if (service == null) return NotFound();
            _context.ServiceAttributes.RemoveRange(service.ServiceAttributes);
            _context.Services.Remove(service);
            await _context.SaveChangesAsync();
            return RedirectToAction("MyServices");
        }

        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (string.IsNullOrEmpty(model.OldPassword) || string.IsNullOrEmpty(model.NewPassword))
            {
                ModelState.AddModelError(string.Empty, "Old password and new password are required.");
                return View(model);
            }
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
                if (result.Succeeded)
                {
                    TempData["Success"] = "Password changed successfully.";
                    return RedirectToAction("Dashboard");
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            return View(model);
        }
    }
} 