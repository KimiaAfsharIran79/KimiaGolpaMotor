using Microsoft.AspNetCore.Mvc;

namespace GolpaMotor.Controllers
{
    public class UserManagementController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
