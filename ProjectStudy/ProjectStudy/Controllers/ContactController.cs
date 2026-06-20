using Microsoft.AspNetCore.Mvc;

namespace ProjectStudy.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Contact()
        {
            return View();
        }
    }
}
