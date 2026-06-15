using System.ComponentModel.DataAnnotations;

namespace GolpaMotor.Models.ViewModels.WarrantyManagement
{
    public class RegisterationCardViewModel
    {
        [StringLength(50, MinimumLength = 3, ErrorMessage = "شماره سریال باید بین ۳ تا 50 کاراکتر باشد.")]
        [Required(ErrorMessage = "شماره سریال اجباری است.")]
        [Display(Name = "شماره سریال")]
        public string SerialNumber { get; set; }

        [StringLength(50, MinimumLength = 3, ErrorMessage = "رمز باید بین ۳ تا 50 کاراکتر باشد.")]
        [Required(ErrorMessage = "رمز اجباری است.")]
        [Display(Name = "رمز")]
        public string ScratchedCode { get; set; }

        [StringLength(50, MinimumLength = 3, ErrorMessage = "شماره موبایل باید بین ۳ تا 50 کاراکتر باشد.")]
        [Required(ErrorMessage = "شماره موبایل اجباری است.")]
        [Display(Name = "شماره موبایل")]
        public string CustomerPhoneNumber { get; set; }       

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        
        // نقش‌های انتخاب شده
        public List<int> CustomerTypeIds { get; set; } = new();
    }
}