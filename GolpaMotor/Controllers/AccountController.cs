using System.Threading.Tasks;
using DomainModel.Models;
using GolpaMotor.Models.ViewModels.UserManagement;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity.UI.Services;
using DataAccess.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Security.Claims;

namespace GolpaMotor.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailSender _emailSender;
        private readonly DomainModel.Models.GolpaMotorDbContext _db;
        private readonly Microsoft.AspNetCore.Identity.RoleManager<IdentityRole> _roleManager;
        private readonly IUserRepository _userRepository;

        public AccountController(UserManager<ApplicationUser> userManager, IUserRepository userRepository, SignInManager<ApplicationUser> signInManager, IEmailSender emailSender, DomainModel.Models.GolpaMotorDbContext db, Microsoft.AspNetCore.Identity.RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _db = db;
            _roleManager = roleManager;
            _userRepository = userRepository;
        }

  
        [HttpGet("Admin")]
        public async Task<IActionResult> Index()
        {
            IEnumerable<DomainModel.ViewModels.UserListItems> DbUsers =await _userRepository.GetAllUsers();
            IEnumerable<UserListItems> userListViewModel = new List<UserListItems>();
            if (DbUsers.Any())
            {
                userListViewModel = DbUsers.Select(u => new UserListItems
                {
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    RegisterDate = u.RegisterDate,
                    Province = u.Province,
                    City = u.City,
                    PhoneNumber = u.PhoneNumber
                }).ToList();
            }
           

            return View(userListViewModel);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string returnUrl = "Account/Index")
        {
            var vm = new LoginViewModel { ReturnUrl = returnUrl };
            return View(vm);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register(string returnUrl = null)
        {
            var vm = new RegisterViewModel { ReturnUrl = returnUrl };
            vm.Provinces = _db.Provinces.Select(p => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(p.Name, p.ProvinceID.ToString())).ToList();
            // populate roles
            vm.Roles = _roleManager.Roles.Select(r => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(r.Name, r.Name)).ToList();
            return View(vm);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Provinces = _db.Provinces.Select(p => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(p.Name, p.ProvinceID.ToString())).ToList();
                if (model.ProvinceID.HasValue)
                {
                    model.Cities = _db.Cities.Where(c => c.ProvinceID == model.ProvinceID.Value)
                        .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(c.Name, c.CityID.ToString())).ToList();
                }
                model.Roles = _roleManager.Roles.Select(r => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(r.Name, r.Name)).ToList();
                return View(model);
            }

            // Validate selected province and city
            if (!model.ProvinceID.HasValue)
            {
                ModelState.AddModelError("ProvinceID", "Please select a province.");
            }
            if (!model.CityID.HasValue)
            {
                ModelState.AddModelError("CityID", "Please select a city.");
            }
            if (!ModelState.IsValid)
            {
                model.Provinces = _db.Provinces.Select(p => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(p.Name, p.ProvinceID.ToString())).ToList();
                if (model.ProvinceID.HasValue)
                {
                    model.Cities = _db.Cities.Where(c => c.ProvinceID == model.ProvinceID.Value)
                        .Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(c.Name, c.CityID.ToString())).ToList();
                }
                model.Roles = _roleManager.Roles.Select(r => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(r.Name, r.Name)).ToList();
                return View(model);
            }

            var city = await _db.Cities.FindAsync(model.CityID.Value);
            if (city == null || city.ProvinceID != model.ProvinceID.Value)
            {
                ModelState.AddModelError(string.Empty, "Selected city is invalid for the selected province.");
                model.Provinces = _db.Provinces.Select(p => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(p.Name, p.ProvinceID.ToString())).ToList();
                model.Cities = _db.Cities.Where(c => c.ProvinceID == model.ProvinceID.Value).Select(c => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(c.Name, c.CityID.ToString())).ToList();
                model.Roles = _roleManager.Roles.Select(r => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(r.Name, r.Name)).ToList();
                return View(model);
            }

            var user = new ApplicationUser { UserName = model.Email, Email = model.Email, PhoneNumber = model.PhoneNumber, FirstName = model.FirstName, LastName = model.LastName, ProvinceID = model.ProvinceID.Value, CityID = model.CityID.Value };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                // generate email confirmation token and send email if needed
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var confirmUrl = Url.Action("ConfirmEmail", "Account", new { userId = user.Id, token }, Request.Scheme);
                await _emailSender.SendEmailAsync(user.Email, "Confirm your email", $"Please confirm your account by <a href=\"{confirmUrl}\">clicking here</a>.");

                await _signInManager.SignInAsync(user, isPersistent: false);
                // assign role if provided
                if (!string.IsNullOrEmpty(model.Role))
                {
                    // ensure role exists
                    if (await _roleManager.RoleExistsAsync(model.Role))
                    {
                        await _userManager.AddToRoleAsync(user, model.Role);
                    }
                }
                if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                    return Redirect(model.ReturnUrl);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                return RedirectToAction("Index", "Home");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return RedirectToAction("Index", "Home");

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
                return View("ConfirmEmail");

            return View("Error");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
            {
                // Don't reveal that the user does not exist or is not confirmed
                return RedirectToAction("ForgotPasswordConfirmation");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var callbackUrl = Url.Action("ResetPassword", "Account", new { token, email = model.Email }, Request.Scheme);
            await _emailSender.SendEmailAsync(model.Email, "Reset Password", $"Please reset your password by <a href=\"{callbackUrl}\">clicking here</a>.");

            return RedirectToAction("ForgotPasswordConfirmation");
        }

        [HttpGet]
        public IActionResult ForgotPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string token = null, string email = null)
        {
            if (token == null || email == null)
                return RedirectToAction("Index", "Home");
            var vm = new ResetPasswordViewModel { Token = token, Email = email };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction("ResetPasswordConfirmation");
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult ResetPasswordConfirmation()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Manage()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Login");

            var vm = new ManageViewModel { Email = user.Email ?? string.Empty, UserName = user.UserName ?? string.Empty };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(string returnUrl = null)
        {
            await _signInManager.SignOutAsync();
            if (Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Cities(int provinceId)
        {
            var cities = _db.Cities.Where(c => c.ProvinceID == provinceId)
                .Select(c => new { id = c.CityID, name = c.Name })
                .ToList();
            return Json(cities);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ExternalLogin(string provider, string returnUrl = null)
        {
            var redirectUrl = Url.Action("ExternalLoginCallback", "Account", new { returnUrl });
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(provider, redirectUrl);
            return Challenge(properties, provider);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> ExternalLoginCallback(string returnUrl = null, string remoteError = null)
        {
            if (remoteError != null)
            {
                ModelState.AddModelError(string.Empty, $"Error from external provider: {remoteError}");
                return RedirectToAction(nameof(Login));
            }

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return RedirectToAction(nameof(Login));

            var signInResult = await _signInManager.ExternalLoginSignInAsync(info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);
            if (signInResult.Succeeded)
            {
                return RedirectToLocal(returnUrl);
            }

            // If the user does not have an account, prompt to create one
            var email = info.Principal.FindFirstValue(System.Security.Claims.ClaimTypes.Email);
            return View("ExternalLoginConfirmation", new ExternalLoginViewModel { Email = email, ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExternalLoginConfirmation(ExternalLoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var info = await _signInManager.GetExternalLoginInfoAsync();
            if (info == null)
                return RedirectToAction(nameof(Login));

            var user = new ApplicationUser { UserName = model.Email, Email = model.Email };
            var result = await _userManager.CreateAsync(user);
            if (result.Succeeded)
            {
                result = await _userManager.AddLoginAsync(user, info);
                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToLocal(model.ReturnUrl);
                }
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult LoginWith2fa(string returnUrl = null)
        {
            var vm = new LoginWith2faViewModel { ReturnUrl = returnUrl };
            return View(vm);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginWith2fa(LoginWith2faViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _signInManager.GetTwoFactorAuthenticationUserAsync();
            if (user == null) return RedirectToAction(nameof(Login));

            var result = await _signInManager.TwoFactorSignInAsync("Authenticator", model.TwoFactorCode, model.RememberMe, rememberClient: false);
            if (result.Succeeded) return RedirectToLocal(model.ReturnUrl);
            if (result.IsLockedOut) return View("Lockout");

            ModelState.AddModelError(string.Empty, "Invalid authenticator code.");
            return View(model);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult LoginWithRecoveryCode(string returnUrl = null)
        {
            var vm = new LoginWithRecoveryCodeViewModel { ReturnUrl = returnUrl };
            return View(vm);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginWithRecoveryCode(LoginWithRecoveryCodeViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _signInManager.TwoFactorRecoveryCodeSignInAsync(model.RecoveryCode);
            if (result.Succeeded) return RedirectToLocal(model.ReturnUrl);
            if (result.IsLockedOut) return View("Lockout");

            ModelState.AddModelError(string.Empty, "Invalid recovery code.");
            return View(model);
        }

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }

    }
}
