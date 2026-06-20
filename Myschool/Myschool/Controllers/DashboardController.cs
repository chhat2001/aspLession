using Microsoft.AspNetCore.Mvc;

namespace Myschool.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}