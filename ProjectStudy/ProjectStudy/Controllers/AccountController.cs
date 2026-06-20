using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ProjectStudy.Models;
using ProjectStudy.Data;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ProjectStudy.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string SessionUser = "SessionUser";
        private const string SessionUserId = "SessionUserId";

        public AccountController(ApplicationDbContext context) => _context = context;

        // --- REGISTER ---
        [HttpGet]
        public IActionResult Register() => IsLoggedIn() ? RedirectToAction("Dashboard") : View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string username, string email, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "All fields are required.");
                return View();
            }

            // Check if user exists
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.name.ToLower() == username.ToLower());
            if (existingUser != null)
            {
                ModelState.AddModelError("", "Username already exists.");
                return View();
            }

            var user = new User
            {
                name = username,
                Email = email,
                password = HashPassword(password),
                status = "Active"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Auto login after register
            HttpContext.Session.SetString(SessionUser, user.name);
            HttpContext.Session.SetInt32(SessionUserId, user.Id);

            return RedirectToAction("Dashboard");
        }

        // --- LOGIN ---
        [HttpGet]
        public IActionResult Login() => IsLoggedIn() ? RedirectToAction("Dashboard") : View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Username and password are required.");
                return View();
            }

            var hashedPassword = HashPassword(password);

            var user = await _context.Users.FirstOrDefaultAsync(u =>
                u.name.ToLower() == username.ToLower() && u.password == hashedPassword);

            if (user == null)
            {
                ModelState.AddModelError("", "Incorrect username or password.");
                return View();
            }

            HttpContext.Session.SetString(SessionUser, user.name);
            HttpContext.Session.SetInt32(SessionUserId, user.Id);

            return RedirectToAction("Dashboard");
        }

        // --- DASHBOARD ---
        public IActionResult Dashboard()
        {
            if (!IsLoggedIn()) return RedirectToAction("Login");
            ViewBag.Username = HttpContext.Session.GetString(SessionUser);
            return View();
        }

        // --- LOGOUT ---
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // --- LIST USERS ---
        public async Task<IActionResult> ListUser() => IsLoggedIn() ? View(await _context.Users.ToListAsync()) : RedirectToAction("Login");

        // --- GET SINGLE USER (AJAX) ---
        [HttpGet]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return Json(new { success = false, message = "User not found" });

            return Json(new { success = true, data = user });
        }

        // --- SAVE USER (ADD OR EDIT) ---
        [HttpPost]
        public async Task<IActionResult> SaveUser([FromBody] User user)
        {
            try
            {
                if (!ModelState.IsValid)
                    return Json(new { success = false, message = "Invalid data" });

                if (user.Id == 0)
                {
                    // New user
                    user.password = HashPassword(user.password ?? "default123");
                    _context.Users.Add(user);
                }
                else
                {
                    // Update existing user
                    var existing = await _context.Users.FindAsync(user.Id);
                    if (existing == null)
                        return Json(new { success = false, message = "User not found" });

                    existing.name = user.name;
                    existing.Email = user.Email;
                    existing.status = user.status;

                    // Update password only if changed
                    if (!string.IsNullOrEmpty(user.password) && user.password != "********")
                        existing.password = HashPassword(user.password);

                   
                }

                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Saved successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // --- DELETE USER ---
        [HttpPost]
        public async Task<IActionResult> DeleteUser([FromBody] int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                    return Json(new { success = false, message = "User not found" });

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = "Deleted successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // --- HELPERS ---
        private bool IsLoggedIn() => HttpContext.Session.GetString(SessionUser) != null;

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(password))).ToLower();
        }
    }
}
