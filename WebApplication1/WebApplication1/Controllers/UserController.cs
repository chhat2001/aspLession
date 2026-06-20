using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebApplication1.Controllers
{
    //[Authorize(Roles = "name")] // បន្ថែមបើចង់កំណត់តែ Admin ទេអាចមើល
    public class UserController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        public UserController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        // បង្ហាញបញ្ជីអ្នកប្រើប្រាស់
        public async Task<IActionResult> UserList()
        {
            var users = await _userManager.Users
                .Select(u => new UserListViewModel
                {
                    Id = u.Id,
                    UserName = u.UserName,
                    Email = u.Email,
                    EmailConfirmed = u.EmailConfirmed,
                    PhoneNumber = u.PhoneNumber,
                    LockoutEnabled = u.LockoutEnabled
                })
                .OrderBy(u => u.UserName)
                .ToListAsync();

            return View(users);
        }

        // ================= CREATE =================
        [HttpPost]
        public async Task<IActionResult> Create(string username, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email))
                return BadRequest("Username និង Email មិនអាចទទេ");

            var user = new IdentityUser
            {
                UserName = username,
                Email = email,
                EmailConfirmed = true // បើចង់ឲ្យ confirmed ភ្លាម (សម្រាប់ testing)
            };

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                return BadRequest(string.Join(", ", result.Errors.Select(e => e.Description)));

            return Ok("បង្កើតអ្នកប្រើបានជោគជ័យ");
        }

        // ================= EDIT =================
        [HttpPost]
        public async Task<IActionResult> Edit(string id, string username, string email)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound("រកមិនឃើញអ្នកប្រើ");

            user.UserName = username;
            user.Email = email;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return BadRequest(string.Join(", ", result.Errors.Select(e => e.Description)));

            return Ok("កែប្រែជោគជ័យ");
        }

        // ================= DELETE =================
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound("រកមិនឃើញអ្នកប្រើ");

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                return BadRequest(string.Join(", ", result.Errors.Select(e => e.Description)));

            return Ok("លុបជោគជ័យ");
        }
    }

    // DTO សម្រាប់បង្ហាញ list (បង្កើតថ្មីនៅក្នុង folder Models ឬនៅក្នុង controller ក៏បាន)
    public class UserListViewModel
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public string PhoneNumber { get; set; }
        public bool LockoutEnabled { get; set; }
    }
}