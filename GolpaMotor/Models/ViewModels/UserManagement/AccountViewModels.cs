using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace GolpaMotor.Models.ViewModels.UserManagement
{
    public class RegisterViewModel
    {

        [Display(Name = "آدرس ایمیل")]
        public string Email { get; set; } = null!;


        [Required(ErrorMessage = "لطفاً رمز عبور را وارد کنید.")]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور")]
        public string Password { get; set; }

        [Required(ErrorMessage = "لطفاً تکرار رمز عبور را وارد کنید.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "رمز عبور و تکرار آن یکسان نیست.")]
        [Display(Name = "تکرار رمز عبور")]
        public string ConfirmPassword { get; set; }

        [Required(ErrorMessage = "لطفاً نام خود را وارد کنید.")]
        [MaxLength(60)]
        [Display(Name = "نام")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "لطفاً نام خانوادگی خود را وارد کنید.")]
        [MaxLength(60)]
        [Display(Name = "نام خانوادگی")]
        public string LastName { get; set; }


        [Required]
        //[RegularExpression("/^(\\+\\d{1,3}[- ]?)?\\d{10}$/")]
        [StringLength(15, MinimumLength = 10)]
        [Display(Name = "موبایل")]
        public string PhoneNumber { get; set; } = null!;

        [Display(Name = "استان")]
        public int? ProvinceID { get; set; }

        [Display(Name = "شهر")]
        public int? CityID { get; set; }

        public IEnumerable<SelectListItem>? Provinces { get; set; }

        public IEnumerable<SelectListItem>? Cities { get; set; }

        public IEnumerable<SelectListItem>? Roles { get; set; }

        public string? Role { get; set; }

        public string? ReturnUrl { get; internal set; }
    }

    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;
    }

    public class ResetPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = null!;

        public string Token { get; set; } = null!;
    }

    public class ManageViewModel
    {
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
    }

    public class ExternalLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }

    public class LoginWith2faViewModel
    {
        [Required]
        [Display(Name = "Authenticator code")]
        public string TwoFactorCode { get; set; } = string.Empty;

        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    public class LoginWithRecoveryCodeViewModel
    {
        [Required]
        [Display(Name = "Recovery code")]
        public string RecoveryCode { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }
}
