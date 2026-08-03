using Microsoft.AspNetCore.Mvc;

namespace CollegeERP.UI.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
    }
}
