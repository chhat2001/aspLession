using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace WebApplication1.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            ILogger<LoginModel> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }
        public string ReturnUrl { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Please in put Username or Email")]
            public string UserNameOrEmail { get; set; }

            [Required(ErrorMessage = "Please in put Password")]

            [DataType(DataType.Password)]
            public string Password { get; set; }

            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl ?? Url.Content("~/");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            if (!ModelState.IsValid)
                return Page();

            var input = Input.UserNameOrEmail.Trim();

            // 🔥 KEY PART
            var user = await _userManager.FindByNameAsync(input)
                    ?? await _userManager.FindByEmailAsync(input);

            if (user == null)
            {
                ModelState.AddModelError("", "Username ឬ Email មិនត្រឹមត្រូវ");
                return Page();
            }

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName,
                Input.Password,
                Input.RememberMe,
                lockoutOnFailure: false);

            //if (result.Succeeded)
            //{
            //    _logger.LogInformation("User logged in.");
            //    return LocalRedirect(returnUrl);
            //}
            if (result.Succeeded)
            {
                _logger.LogInformation("User logged in.");

                // ⭐ Redirect to Dashboard
                return RedirectToAction("Dashboard", "User");
            }


            ModelState.AddModelError("", "ពាក្យសម្ងាត់មិនត្រឹមត្រូវ");
            return Page();
        }

    }
}
