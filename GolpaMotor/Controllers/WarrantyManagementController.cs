using DataAccess.Services;
using DomainModel.Models;
using GolpaMotor.Models.ViewModels.WarrantyManagement;
using GolpaMotor.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GolpaMotor.Controllers
{
    public class WarrantyManagementController : Controller
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly ICardRegistrationRepository repo;


        public WarrantyManagementController(ICardRegistrationRepository repo,
               UserManager<ApplicationUser> userManager,
               RoleManager<IdentityRole> roleManager)
        {
            this.repo = repo;
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        // صفحه فرم
        public IActionResult Index()
        {
            return View();
        }

        // ثبت گارانتی
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterationCardViewModel request)
        {
            if (!ModelState.IsValid)
                return View("Index", request);

            // بررسی کارت
            var card = await repo.GetBySerialAsync(request.SerialNumber, request.ScratchedCode);

            if (card == null)
            {
                ModelState.AddModelError("", "کارت معتبر نیست");
                return View("Index", request);
            }

            //  پیدا کردن کاربر با شماره موبایل
            var user = await userManager.Users
                .FirstOrDefaultAsync(x => x.PhoneNumber == request.CustomerPhoneNumber);

            //  اگر کاربر وجود نداشت → ساخت User
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = request.CustomerPhoneNumber,
                    PhoneNumber = request.CustomerPhoneNumber,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    EmailConfirmed = true,
                    IsActive = true,
                    IsConfirmedCode = true
                };

                var createResult = await userManager.CreateAsync(user);

                if (!createResult.Succeeded)
                {
                    ModelState.AddModelError("", "خطا در ایجاد کاربر");
                    return View("Index", request);
                }

                //  دادن Role
                await userManager.AddToRoleAsync(user, "Customer");
            }
            else
            {
                // اگر کاربر هست ولی Role ندارد
                if (!await userManager.IsInRoleAsync(user, "Customer"))
                {
                    await userManager.AddToRoleAsync(user, "Customer");
                }
            }

            var userId = user.Id;

            //  ثبت گارانتی
            await repo.AddRegistration(new CardRegistration
            {
                WarrantyCardID = card.WarrantyCardID,
                UserID = userId,
                SerialNumber = request.SerialNumber,
                ScratchedCode = request.ScratchedCode,
                CustomerPhoneNumber = request.CustomerPhoneNumber,
                CreatedAt = DateTime.UtcNow
            });

            //  ثبت امتیاز
            await repo.AddTransaction(new PointTransaction
            {
                UserID = userId,
                PointsAmount = 10,
                PointTransactionDate = DateTime.UtcNow,
                Description = "ثبت کارت گارانتی"
            });

            //  ثبت CustomerType
            if (request.CustomerTypeIds != null)
            {
                foreach (var typeId in request.CustomerTypeIds)
                {
                    await repo.AddUserCustomerType(new UserCustomerType
                    {
                        UserID = userId,
                        CustomerTypeID = typeId
                    });
                }
            }

            //  ذخیره نهایی
            await repo.SaveChangesAsync();

            TempData["Success"] = "ثبت با موفقیت انجام شد";

            return RedirectToAction("Index");
        }       
        
    }
}
