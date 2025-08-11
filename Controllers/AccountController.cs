using System;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using HelpdeskModule.Models;
using HelpdeskModule.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace HelpdeskModule.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Register (Only accessible to Admins)
        public IActionResult Register()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Only Admins can register users.";
                return RedirectToAction("Login");
            }
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(EmployeeRegistration employee)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Only Admins can register users.";
                return RedirectToAction("Login");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Check if EmployeeID exists
                    var existingUser = _context.Employees.FirstOrDefault(e => e.EmployeeID == employee.EmployeeID);
                    if (existingUser != null)
                    {
                        ModelState.AddModelError("EmployeeID", "User with this Employee ID already exists.");
                        return View(employee);
                    }

                    // Validate Role
                    if (!new[] { "Admin", "Helpdesk", "Employee" }.Contains(employee.Role))
                    {
                        ModelState.AddModelError("Role", "Invalid role selected.");
                        return View(employee);
                    }

                    // Log employee data for debugging
                    Console.WriteLine($"Registering user: EmployeeID={employee.EmployeeID}, Name={employee.Name}, Role={employee.Role}");

                    // Hash password and save
                    employee.HashPassword();
                    _context.Employees.Add(employee);
                    _context.SaveChanges();

                    TempData["Success"] = "User registered successfully!";
                    return RedirectToAction("ViewUsers");
                }
                catch (DbUpdateException ex)
                {
                    var innerException = ex.InnerException?.Message ?? ex.Message;
                    Console.WriteLine($"DbUpdateException: {innerException}");
                    ModelState.AddModelError("", $"Error registering user: {innerException}");
                    return View(employee);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                    ModelState.AddModelError("", $"Unexpected error registering user: {ex.Message}");
                    return View(employee);
                }
            }

            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            Console.WriteLine("Validation errors: " + string.Join(", ", errors));
            return View(employee);
        }

        // GET: /Account/ViewUsers (List all users, Admin-only)
        public IActionResult ViewUsers()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Only Admins can view users.";
                return RedirectToAction("Login");
            }

            var users = _context.Employees.ToList();
            return View(users);
        }

        // GET: /Account/EditUser/{id}
        public IActionResult EditUser(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Only Admins can edit users.";
                return RedirectToAction("Login");
            }

            var user = _context.Employees.FirstOrDefault(e => e.EmployeeID == id);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("ViewUsers");
            }

            var model = new EditUserViewModel
            {
                EmployeeID = user.EmployeeID,
                Name = user.Name,
                Role = user.Role
            };

            return View(model);
        }

        // POST: /Account/EditUser/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditUser(int id, EditUserViewModel model)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Only Admins can edit users.";
                return RedirectToAction("Login");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingUser = _context.Employees.FirstOrDefault(e => e.EmployeeID == id);
                    if (existingUser == null)
                    {
                        TempData["Error"] = "User not found.";
                        return RedirectToAction("ViewUsers");
                    }

                    // Check for EmployeeID conflict
                    var duplicateUser = _context.Employees.FirstOrDefault(e => e.EmployeeID == model.EmployeeID && e.EmployeeID != id);
                    if (duplicateUser != null)
                    {
                        ModelState.AddModelError("EmployeeID", "User with this Employee ID already exists.");
                        return View(model);
                    }

                    // Validate Role
                    if (!new[] { "Admin", "Helpdesk", "Employee" }.Contains(model.Role))
                    {
                        ModelState.AddModelError("Role", "Invalid role selected.");
                        return View(model);
                    }

                    // Update fields (excluding Password)
                    existingUser.EmployeeID = model.EmployeeID;
                    existingUser.Name = model.Name;
                    existingUser.Role = model.Role;

                    _context.SaveChanges();
                    TempData["Success"] = "User details updated successfully!";
                    return RedirectToAction("ViewUsers");
                }
                catch (DbUpdateException ex)
                {
                    var innerException = ex.InnerException?.Message ?? ex.Message;
                    Console.WriteLine($"DbUpdateException: {innerException}");
                    ModelState.AddModelError("", $"Error updating user: {innerException}");
                    return View(model);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                    ModelState.AddModelError("", $"Unexpected error updating user: {ex.Message}");
                    return View(model);
                }
            }

            return View(model);
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(EmployeeRegistration employee)
        {
            var user = _context.Employees
                .FirstOrDefault(e => e.EmployeeID == employee.EmployeeID);

            if (user != null && user.VerifyPassword(employee.Password))
            {
                HttpContext.Session.SetInt32("EmployeeID", user.EmployeeID);
                HttpContext.Session.SetString("Role", user.Role);
                return RedirectToAction("Dashboard", "Home");
            }

            ViewBag.Error = "Invalid Employee ID or Password";
            return View();
        }

        // GET: /Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Existing ChangePassword actions (to be replaced)
        // GET: /Account/ChangePassword
        public IActionResult ChangePassword()
        {
            return RedirectToAction("Login");
        }

        // POST: /Account/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(int EmployeeID, string CurrentPassword, string NewPassword)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.EmployeeID == EmployeeID);

            if (employee == null)
            {
                ViewBag.Error = "Employee ID not found.";
                return View("Login");
            }

            if (!employee.VerifyPassword(CurrentPassword))
            {
                ViewBag.Error = "Current password is incorrect.";
                return View("Login");
            }

            var passwordRegex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{6,}$");
            if (!passwordRegex.IsMatch(NewPassword))
            {
                ViewBag.Error = "New password must include at least one uppercase letter, one lowercase letter, one digit, and one special character.";
                return View("Login");
            }

            employee.Password = NewPassword;
            employee.HashPassword();
            _context.SaveChanges();

            ViewBag.Success = "Password changed successfully!";
            return View("Login");
        }

        // Debugging action for password hashing
        public IActionResult GenerateHash(string password)
        {
            var employee = new EmployeeRegistration { Password = password };
            employee.HashPassword();
            return Content("Hashed Password: " + employee.Password);
        }

        // NEW: GET /Account/AdminChangePassword/{id}
        public IActionResult AdminChangePassword(int id)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Only Admins can change passwords.";
                return RedirectToAction("Login");
            }

            var user = _context.Employees.FirstOrDefault(e => e.EmployeeID == id);
            if (user == null)
            {
                TempData["Error"] = "User not found.";
                return RedirectToAction("ViewUsers");
            }

            var model = new AdminChangePasswordViewModel
            {
                EmployeeID = user.EmployeeID,
                Name = user.Name
            };

            return View(model);
        }

        // NEW: POST /Account/AdminChangePassword/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AdminChangePassword(int id, AdminChangePasswordViewModel model)
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
            {
                TempData["Error"] = "Only Admins can change passwords.";
                return RedirectToAction("Login");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var user = _context.Employees.FirstOrDefault(e => e.EmployeeID == id);
                    if (user == null)
                    {
                        TempData["Error"] = "User not found.";
                        return RedirectToAction("ViewUsers");
                    }

                    // Update password
                    user.Password = model.NewPassword;
                    user.HashPassword();
                    _context.SaveChanges();

                    TempData["Success"] = "Password updated successfully!";
                    return RedirectToAction("ViewUsers");
                }
                catch (DbUpdateException ex)
                {
                    var innerException = ex.InnerException?.Message ?? ex.Message;
                    Console.WriteLine($"DbUpdateException: {innerException}");
                    ModelState.AddModelError("", $"Error updating password: {innerException}");
                    return View(model);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Unexpected error: {ex.Message}");
                    ModelState.AddModelError("", $"Unexpected error updating password: {ex.Message}");
                    return View(model);
                }
            }

            return View(model);
        }
    }
}