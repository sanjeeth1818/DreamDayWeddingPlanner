using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using DreamDayWeddingPlanner.Models;
using DreamDayWeddingPlanner.Services;
using DreamDayWeddingPlanner.Models.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace DreamDayWeddingPlanner.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly EmailService _emailService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            EmailService emailService,
            IConfiguration configuration,
            ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _configuration = configuration;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        /// <summary>
        /// Handles user registration with comprehensive validation and exception handling
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            try
            {
                // Validate email format using regex pattern
                if (!System.Text.RegularExpressions.Regex.IsMatch(model.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    ModelState.AddModelError("Email", "Please enter a valid email address.");
                    return View(model);
                }

                // Validate password complexity
                if (!System.Text.RegularExpressions.Regex.IsMatch(model.Password, 
                    @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"))
                {
                    ModelState.AddModelError("Password", 
                        "Password must contain at least 8 characters, one uppercase letter, one lowercase letter, one number and one special character.");
                    return View(model);
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        // Check for duplicate email
                        var existingUser = await _userManager.FindByEmailAsync(model.Email);
                        if (existingUser != null)
                        {
                            ModelState.AddModelError("Email", "This email is already registered.");
                            return View(model);
                        }

                        var user = new User
                        {
                            UserName = model.Email,
                            Email = model.Email,
                            Name = model.Name,
                            Role = model.Role,
                            CreatedAt = DateTime.UtcNow
                        };

                        var result = await _userManager.CreateAsync(user, model.Password);

                        if (result.Succeeded)
                        {
                            try
                            {
                                await _userManager.AddToRoleAsync(user, model.Role);

                                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                                var verificationLink = Url.Action("ConfirmEmail", "Auth",
                                    new { userId = user.Id, token = token }, Request.Scheme);

                                await _emailService.SendVerificationEmailAsync(user.Email, verificationLink);

                                TempData["RegisterMessage"] = "Registration successful! Please check your email to confirm your account.";
                                return RedirectToAction("Login");
                            }
                            catch (Exception ex)
                            {
                                // Log the error
                                _logger.LogError($"Error during user role assignment or email sending: {ex.Message}");
                                ModelState.AddModelError(string.Empty, "An error occurred during registration. Please try again.");
                                return View(model);
                            }
                        }

                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                    catch (DbUpdateException ex)
                    {
                        _logger.LogError($"Database error during user creation: {ex.Message}");
                        ModelState.AddModelError(string.Empty, "An error occurred while creating your account. Please try again.");
                        return View(model);
                    }
                }

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error during registration: {ex.Message}");
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again later.");
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        /// <summary>
        /// Handles user login with security features, validation, and exception handling
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            try
            {
                if (!string.IsNullOrEmpty(model.Email) && 
                    !System.Text.RegularExpressions.Regex.IsMatch(model.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    ModelState.AddModelError("Email", "Please enter a valid email address.");
                    return View(model);
                }

                if (ModelState.IsValid)
                {
                    try
                    {
                        var user = await _userManager.FindByEmailAsync(model.Email);
                        if (user == null)
                        {
                            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                            return View(model);
                        }

                        if (!await _userManager.IsEmailConfirmedAsync(user))
                        {
                            ModelState.AddModelError(string.Empty, 
                                "You must confirm your email before logging in. Please check your inbox.");
                            return View(model);
                        }

                        if (await _userManager.IsLockedOutAsync(user))
                        {
                            ModelState.AddModelError(string.Empty, 
                                "Your account has been locked due to too many failed attempts. Please try again later.");
                            return View(model);
                        }

                        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, 
                            model.RememberMe, lockoutOnFailure: true);

                        if (result.Succeeded)
                        {
                            try
                            {
                                await _userManager.ResetAccessFailedCountAsync(user);

                                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                                {
                                    return Redirect(returnUrl);
                                }

                                switch (user.Role)
                                {
                                    case "Vendor":
                                        return RedirectToAction("Dashboard", "Vendor");
                                    case "Admin":
                                        return RedirectToAction("Index", "Admin");
                                    case "Couple":
                                        return RedirectToAction("Dashboard", "Couple");
                                    case "Planner":
                                        return RedirectToAction("Dashboard", "Planner");
                                    default:
                                        return RedirectToAction("Index", "Home");
                                }
                            }
                            catch (Exception ex)
                            {
                                _logger.LogError($"Error during post-login processing: {ex.Message}");
                                ModelState.AddModelError(string.Empty, "An error occurred during login. Please try again.");
                                return View(model);
                            }
                        }

                        if (result.IsLockedOut)
                        {
                            ModelState.AddModelError(string.Empty, 
                                "Your account has been locked due to too many failed attempts. Please try again later.");
                            return View(model);
                        }

                        await _userManager.AccessFailedAsync(user);
                        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Error during login process: {ex.Message}");
                        ModelState.AddModelError(string.Empty, "An error occurred during login. Please try again.");
                        return View(model);
                    }
                }

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error during login: {ex.Message}");
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again later.");
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult AdminLogin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AdminLogin(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // DEBUG: Print all users and their roles
                var allUsers = await _userManager.Users.ToListAsync();
                foreach (var u in allUsers)
                {
                    Console.WriteLine($"User: {u.Email}, Role: {u.Role}, LockoutEnd: {u.LockoutEnd}");
                }

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null && user.Role == "Admin")
                {
                    var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, false, lockoutOnFailure: false);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Index", "Admin");
                    }
                }
                ModelState.AddModelError(string.Empty, "Invalid admin login attempt.");
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (userId == null || token == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                return View("ConfirmEmail");
            }

            return View("Error");
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Handles password change with security validation and exception handling
        /// </summary>
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            try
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

                try
                {
                    if (!await _userManager.CheckPasswordAsync(user, model.OldPassword))
                    {
                        ModelState.AddModelError("OldPassword", "Current password is incorrect.");
                        return View(model);
                    }

                    if (!System.Text.RegularExpressions.Regex.IsMatch(model.NewPassword, 
                        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$"))
                    {
                        ModelState.AddModelError("NewPassword", 
                            "Password must contain at least 8 characters, one uppercase letter, one lowercase letter, one number and one special character.");
                        return View(model);
                    }

                    if (model.OldPassword == model.NewPassword)
                    {
                        ModelState.AddModelError("NewPassword", "New password must be different from current password.");
                        return View(model);
                    }

                    var result = await _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword);
                    if (result.Succeeded)
                    {
                        try
                        {
                            await _signInManager.RefreshSignInAsync(user);
                            TempData["Success"] = "Your password has been changed successfully.";
                            return RedirectToAction("Dashboard", "Home");
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"Error refreshing sign-in after password change: {ex.Message}");
                            ModelState.AddModelError(string.Empty, "Password changed but session refresh failed. Please log in again.");
                            return View(model);
                        }
                    }

                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error during password change process: {ex.Message}");
                    ModelState.AddModelError(string.Empty, "An error occurred while changing your password. Please try again.");
                    return View(model);
                }

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error during password change: {ex.Message}");
                ModelState.AddModelError(string.Empty, "An unexpected error occurred. Please try again later.");
                return View(model);
            }
        }
    }
} 