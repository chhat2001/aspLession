using Microsoft.AspNetCore.Mvc;

namespace createTable.Controllers
{
    public class UserController : Controller
    {
        public IActionResult User()
        {
            return View();
        }
    }
}
