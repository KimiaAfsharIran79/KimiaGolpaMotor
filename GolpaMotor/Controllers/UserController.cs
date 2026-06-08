using Microsoft.AspNetCore.Mvc;

namespace GolpaMotor.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
