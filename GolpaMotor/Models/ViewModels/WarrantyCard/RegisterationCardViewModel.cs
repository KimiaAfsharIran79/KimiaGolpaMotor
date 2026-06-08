using System.ComponentModel.DataAnnotations;

namespace GolpaMotor.Models.ViewModels.WarrantyCard
{
    public class RegisterationCardViewModel
    {
        [Required]
        public string SerialNumber { get; set; }

        [Required]
        public string ScratchedCode { get; set; }

        [Required]
        public string CustomerPhoneNumber { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }
        //[Required]
        //public List<string> CustomerTypes { get; set; } = new();
        // نقش‌های انتخاب شده
        public List<int> CustomerTypeIds { get; set; } = new();
    }
}
