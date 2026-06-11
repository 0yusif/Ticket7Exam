using Microsoft.AspNetCore.Mvc;

namespace Ticket7.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
