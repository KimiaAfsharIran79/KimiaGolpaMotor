using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.ViewModels.FileManagement
{
    public class FileManagementAddEditModel
    {
        public int FileID { get; set; }
        public int UploadingUserID { get; set; }
        public DateTime UploadDate { get; set; }

        public string? PreviousFileName { get; set; }
        public string? PreviousURL { get; set; }

        public string? PreviousThumbnailURL { get; set; }


        [Required(ErrorMessage = "شناسه نوع فایل اجباری است.")]
        [Range(1, int.MaxValue, ErrorMessage = "شناسه نوع فایل باید یک عدد مثبت باشد.")]
        [Display(Name = "شناسه نوع فایل")]
        public int FileTypeID { get; set; }



        [Range(1, long.MaxValue, ErrorMessage = "شناسه محصول باید یک عدد مثبت باشد.")]
        [Display(Name = "شناسه محصول")]
        public long? ProductID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "شناسه وبلاگ باید یک عدد مثبت باشد.")]
        [Display(Name = "شناسه وبلاگ")]
        public int? BlogID { get; set; }




        [Required(ErrorMessage = "انتخاب فایل اجباری است.")]
        [Display(Name = "مسیر فایل")]
        public string FilePath { get; set; }


        [Required(ErrorMessage = "انتخاب فایل اجباری است.")]
        [Display(Name = "عکس کوچک")]
        public string ThumbnailFile {  get; set; }


        [StringLength(50, MinimumLength = 3, ErrorMessage = "نام جایگزین باید بین ۳ تا ۵۰ کاراکتر باشد.")]
        [Display(Name = "نام جایگزین")]
        public string? Alt { get; set; }



        [Range(0, int.MaxValue, ErrorMessage = "ترتیب نمایش باید یک عدد مثبت باشد.")]
        [Display(Name = "ترتیب نمایش")]
        public int? SortOrder { get; set; }


        [Required(ErrorMessage = "وضعیت باید مشخص باشد.")]
        [Display(Name = "پیش‌فرض")]
        public bool IsDefault { get; set; }

    }
}
