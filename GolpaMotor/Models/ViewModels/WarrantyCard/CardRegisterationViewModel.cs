using System.ComponentModel.DataAnnotations;

namespace GolpaMotor.Models.ViewModels.WarrantyCard
{
    public class CardRegisterationViewModel
    {
        [StringLength(50, MinimumLength = 3, ErrorMessage = "شماره سریال باید بین ۳ تا 50 کاراکتر باشد.")]
        [Required(ErrorMessage = "شماره سریال اجباری است.")]
        [Display(Name = "شماره سریال")]
        public string WarrantySerialNumber { get; set; }

        [StringLength(50, MinimumLength = 3, ErrorMessage = "رمز باید بین ۳ تا 50 کاراکتر باشد.")]
        [Required(ErrorMessage = "رمز اجباری است.")]
        [Display(Name = "رمز")]
        public string WarrantyScratchedCode { get; set; }

        [StringLength(50, MinimumLength = 3, ErrorMessage = "شماره موبایل باید بین ۳ تا 50 کاراکتر باشد.")]
        [Required(ErrorMessage = "شماره موبایل اجباری است.")]
        [Display(Name = "شماره موبایل")]
        public string PhoneNumber { get; set; }
    }
}
