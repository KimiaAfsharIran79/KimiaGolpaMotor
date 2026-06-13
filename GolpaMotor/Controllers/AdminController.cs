using GolpaMotor.Models.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GolpaMotor.Controllers
{
   
    public class AdminController : Controller
    {
        [Authorize(Roles ="Admin")]
        public IActionResult Index(ManageViewModel user)
        {
            return View(user);
        }
    }
}
