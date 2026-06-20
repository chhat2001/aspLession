using Microsoft.AspNetCore.Mvc;

namespace ProjectStudy.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
    }
}
