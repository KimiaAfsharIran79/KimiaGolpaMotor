using Microsoft.AspNetCore.Mvc;

namespace GolpaMotor.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
