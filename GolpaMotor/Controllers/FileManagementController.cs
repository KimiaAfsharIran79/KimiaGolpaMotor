
using DomainModel.Models;

using DomainModel.ViewModels.FileManagement;
using Framework.Common;
using Framework.Services.Messages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Framework.Repositories;
using Framework.Services;
using System.Linq;
using System.Security.Claims;
using System.Web;
using DataAccess.Services;
using GolpaMotor.Services;
using GolpaMotor.Models.ViewModels.FileManagement;

namespace GolpaMotor.Controllers
{
    [Authorize(Roles = "Admin")]

    public class FileManagementController : Controller
    {
        private readonly IFileManagementRepository fileManagementRepo;
        private readonly IFileTypeRepository fileTypeRepo;
        private readonly IHostEnvironment env;
        private readonly IFileManager fileManager;
        private readonly IProductRepository productRepo;


        public FileManagementController(IProductRepository _productRepo, IFileManager fileManager, IHostEnvironment env, IFileTypeRepository _fileTypeRepo, IFileManagementRepository _fileManagementRepo)
        {

            this.productRepo = _productRepo;
            this.fileManager = fileManager;
            this.env = env;
            this.fileTypeRepo = _fileTypeRepo;
            this.fileManagementRepo = _fileManagementRepo;
        }

        public async Task InflateFileTypes()
        {
            var fileTypes = await fileTypeRepo.GetAll();
            fileTypes.Insert(0, new DomainModel.ViewModels.FileType.FileTypeListItem
            {
                FileTypeName = "انتخاب کنید",
                FileTypeID = -1
            });
            ViewBag.FileTypes = new SelectList(fileTypes, "FileTypeID", "FileTypeName");
        }

        public async Task<IActionResult> Index(FileManagementSearchModel sm)
        {
            long? ProductID = sm.ProductID.HasValue ? sm.ProductID.Value : (int?)null;

            var ProductName = await productRepo.GetProductNameById(ProductID);
            ViewBag.ProductName = ProductName;

            await InflateFileTypes();
            return View(sm);
        }

        public async Task<IActionResult> FileManagementListAction(FileManagementSearchModel sm)
        {
            var results = await fileManagementRepo.Search(sm);
            return ViewComponent("FileManagementList", results);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteFile(int FileID, int? ProductID, int? BlogID)
        {
            OperationResult op = new OperationResult("DeleteFile");
            var refererUrl = Request.Headers["Referer"].ToString();

            if (!string.IsNullOrEmpty(refererUrl))
            {
                var queryParams = new Uri(refererUrl).Query;
                var productIdFromUrl = HttpUtility.ParseQueryString(queryParams).Get("ProductID");

                ProductID = !string.IsNullOrEmpty(productIdFromUrl) ? (int?)Convert.ToInt32(productIdFromUrl) : ProductID;

            }
            try
            {
                var fileManagement = await fileManagementRepo.Get(FileID);
                if (fileManagement == null || string.IsNullOrEmpty(fileManagement.FilePath) || fileManagement.FilePath.ToLower() == "~/pics/nofile.png" || fileManagement.ThumbnailFile.ToLower() == "~/pics/nofile.png")
                {
                    if (ProductID.HasValue)
                    {
                        TempData["ErrorMessage"] = "File Not Founded";
                        return RedirectToAction("Index", "FileManagement", new { ProductID = ProductID.Value });
                    }

                    TempData["ErrorMessage"] = "File Not Founded";
                    return RedirectToAction("Index", "FileManagement");
                }

                fileManager.RemoveFile(fileManagement.FilePath);
                fileManager.RemoveFile(fileManagement.ThumbnailFile);

                await fileManagementRepo.RemoveFile(FileID);

                if (ProductID.HasValue)
                {
                    TempData["SuccessMessage"] = "Delete Operation was Successfull";
                    return RedirectToAction("Index", "FileManagement", new { ProductID = ProductID.Value });
                }
                TempData["SuccessMessage"] = "Delete Operation was Successfull";
                return RedirectToAction("Index", "FileManagement");
            }
            catch (Exception ex)
            {

                if (ProductID.HasValue)
                {
                    TempData["ErrorMessage"] = "Error Occours:"+ex.Message;
                    return RedirectToAction("Index", "FileManagement", new { ProductID = ProductID.Value });
                }

                TempData["ErrorMessage"] = "Error Occours:" + ex.Message;
                return RedirectToAction("Index", "FileManagement");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int FileID, long? ProductID)
        {
            var specificFile = await fileManagementRepo.Get(FileID);
            fileManager.RemoveFile(specificFile.FilePath);

            var op = await fileManagementRepo.Delete(FileID);

            if (!op.Success)
            {
                await InflateFileTypes();
                TempData["ErrorMessage"] = "Error Occours:"+op.Message;
            }
            if (op.Success)
            {
                TempData["SuccessMessage"] = op.Message;
            }

            if (!ProductID.HasValue)
            {
                var refererUrl = Request.Headers["Referer"].ToString();
                if (!string.IsNullOrEmpty(refererUrl))
                {
                    var queryParams = new Uri(refererUrl).Query;
                    var productIdFromUrl = HttpUtility.ParseQueryString(queryParams).Get("ProductID");
                    ProductID = !string.IsNullOrEmpty(productIdFromUrl) ? (int?)Convert.ToInt32(productIdFromUrl) : null;
                }
            }
            if (ProductID.HasValue)
            {
                return RedirectToAction("Index", "FileManagement", new { ProductID = ProductID.Value });
            }


            return RedirectToAction("Index", "FileManagement");
        }

        public async Task<IActionResult> Update(int FileID)
        {
            var file = await fileManagementRepo.Get(FileID);

            var fileDetails = new FileManagementAddEditModel
            {
                FileID = file.FileID,
                UploadingUserID = file.UploadingUserID,
                UploadDate = file.UploadDate,
                Alt = file.Alt,
                FileTypeID = file.FileTypeID,
                ProductID = file.ProductID,
                FilePath = file.FilePath,
                PreviousThumbnailURL = file.PreviousThumbnailURL,
                ThumbnailFile = file.ThumbnailFile,
                SortOrder = file.SortOrder,
                IsDefault = file.IsDefault,
                PreviousFileName = file.PreviousFileName,
                PreviousURL = file.PreviousURL,
            };
            await InflateFileTypes();
            return View(fileDetails);
        }

        [HttpPost]
        public async Task<IActionResult> Update(FileManagementAddEditModel fileManagement, IFormFile UploadedFile, IFormFile UploadedThumbnailFile)
        {
            var op = new OperationResult("Update");
            var fileToUpdate = new FileManagementAddEditModel();

            // مقداردهی اولیه URL از فیلد مخفی
            fileManagement.FilePath = fileManagement.PreviousURL;
            fileManagement.ThumbnailFile = fileManagement.PreviousThumbnailURL;

            // چک کردن و حذف فایل قبلی در صورت نیاز
            const string DefaultNoFileUrl = "~/pics/nofile.png";
            bool hasNewFile = UploadedFile != null && UploadedFile.Length > 0;

            if (hasNewFile)
            {
                // دریافت فرمت‌های مجاز بر اساس FileTypeID
                var validExtensions = fileManager.GetValidFileExtensions(fileManagement.FileTypeID);

                // بررسی پسوند فایل
                var fileExtension = Path.GetExtension(UploadedFile.FileName).ToLower();
                if (!validExtensions.Contains(fileExtension))
                {
                    await InflateFileTypes();
                    TempData["ErrorMessage"] = "incorrect File Extention";
                    return View(fileManagement);
                }

                // حذف فایل قبلی
                if (!string.IsNullOrEmpty(fileManagement.FilePath) && fileManagement.FilePath.ToLower() != DefaultNoFileUrl.ToLower())
                {
                    fileManager.RemoveFile(fileManagement.FilePath);
                }

                // تعیین مسیر ذخیره‌سازی فایل بر اساس نوع فایل و اینکه بلاگ است یا محصول
                string folderPath = string.Empty;

                if (fileManagement.FileTypeID == 1)  // تصویر
                {
                    if (fileManagement.ProductID > 0)
                        folderPath = Path.Combine("FileManagements", "Product", "Images");
                }
                else if (fileManagement.FileTypeID == 3)  // پی دی اف
                {
                    if (fileManagement.ProductID > 0)
                        folderPath = Path.Combine("FileManagements", "Product", "PDF");
                }

                // ذخیره‌سازی فایل جدید
                op = fileManager.SaveFile(UploadedFile, folderPath, 2048, 157286400);  // 2048KB - 157MB
                if (!op.Success)
                {
                    await InflateFileTypes();
                    TempData["ErrorMessage"] = op.Message;
                    return View(fileManagement);
                }

                fileToUpdate.FilePath = op.Message;
            }
            else
            {
                fileToUpdate.FilePath = fileManagement.PreviousURL;
            }

            // ذخیره Thumbnail
            if (UploadedThumbnailFile != null)
            {
                string thumbnailFolderPath = string.Empty;

                if (fileManagement.FileTypeID == 1)  // برای فایل‌های تصویر
                {
                    if (fileManagement.ProductID > 0)
                        thumbnailFolderPath = Path.Combine("FileManagements", "Product", "Images", "Thumbnail");
                }

                // حذف تصویر Thumbnail قبلی
                if (!string.IsNullOrEmpty(fileManagement.ThumbnailFile) && fileManagement.ThumbnailFile.ToLower() != DefaultNoFileUrl.ToLower())
                {
                    fileManager.RemoveFile(fileManagement.ThumbnailFile);
                }

                // ایجاد دایرکتوری اگر وجود نداشت
                if (!Directory.Exists(thumbnailFolderPath))
                {
                    Directory.CreateDirectory(thumbnailFolderPath);
                }

                // ذخیره تصویر Thumbnail
                op = fileManager.SaveFile(UploadedThumbnailFile, thumbnailFolderPath, 1024, 102400);  // 1MB - 100KB
                if (!op.Success)
                {
                    await InflateFileTypes();
                    TempData["ErrorMessage"] = op.Message;
                    return View(fileManagement);
                }

                fileToUpdate.ThumbnailFile = op.Message;
            }
            else
            {
                fileToUpdate.ThumbnailFile = fileManagement.PreviousThumbnailURL;
            }

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                await InflateFileTypes();
                TempData["ErrorMessage"] = "Error occours";
                return View(fileManagement);
            }

            int registeringUserId = int.Parse(userIdClaim.Value);
            bool isAdmin = User.IsInRole("Admin");

            fileToUpdate.FileID = fileManagement.FileID;
            fileToUpdate.UploadingUserID = registeringUserId;
            fileToUpdate.FileTypeID = fileManagement.FileTypeID;
            fileToUpdate.ProductID = fileManagement.ProductID;
            fileToUpdate.Alt = fileManagement.Alt;
            fileToUpdate.SortOrder = fileManagement.SortOrder;
            fileToUpdate.IsDefault = fileManagement.IsDefault;

            // ** بررسی و حذف تصویر پیش‌فرض از Product یا Blog در صورت نیاز **
            if (fileManagement.IsDefault)
            {
                if (fileManagement.ProductID > 0)
                {
                    await fileManagementRepo.UpdateDefaultImageForProduct(fileManagement.ProductID.Value, fileToUpdate.FilePath);
                }
            }
            else
            {
                if (fileManagement.ProductID > 0)
                {
                    await fileManagementRepo.UpdateDefaultFileForProduct(fileManagement.ProductID.Value, DefaultNoFileUrl);
                }
            }

            // به‌روزرسانی فایل در دیتابیس
            op = await fileManagementRepo.Update(fileToUpdate);

            if (!op.Success)
            {
                await InflateFileTypes();
                TempData["ErrorMessage"] = op.Message;
            }
            else
            {
                TempData["SuccessMessage"] = op.Message;
            }

            string redirectUrl = TempData["RedirectUrl"]?.ToString() ?? "/FileManagement/Index";

            return Redirect(redirectUrl);
        }

        public async Task<IActionResult> Add(long? ProductID)
        {
            await InflateFileTypes();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(FileManagementAddEditViewModel fileManagement)
        {
            var newFile = new FileManagementAddEditModel();

            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                await InflateFileTypes();
                TempData["ErrorMessage"] = "Add Operation Failed";
                return View(fileManagement);
            }

            int registeringUserId = int.Parse(userIdClaim.Value);
            bool isAdmin = User.IsInRole("AdminSite");
            newFile.FileID = fileManagement.FileID;
            newFile.UploadingUserID = registeringUserId;
            newFile.UploadDate = fileManagement.UploadDate;
            newFile.FileTypeID = fileManagement.FileTypeID;
            newFile.Alt = fileManagement.Alt;
            newFile.SortOrder = fileManagement.SortOrder;
            newFile.IsDefault = fileManagement.IsDefault;

            var refererUrl = Request.Headers["Referer"].ToString();

            if (!string.IsNullOrEmpty(refererUrl) && refererUrl.Contains("Product"))
            {
                var queryParams = new Uri(refererUrl).Query;
                var productIdFromUrl = HttpUtility.ParseQueryString(queryParams).Get("ProductID");
            }
            newFile.ProductID = fileManagement.ProductID;

            if (fileManagement.UploadedFile != null)
            {
                // دریافت فرمت‌های مجاز بر اساس FileTypeID
                var validExtensions = fileManager.GetValidFileExtensions(fileManagement.FileTypeID);

                // بررسی پسوند فایل
                var fileExtension = Path.GetExtension(fileManagement.UploadedFile.FileName).ToLower();
                if (!validExtensions.Contains(fileExtension))
                {
                    await InflateFileTypes();
                    TempData["ErrorMessage"] ="File Extention is Invalid";
                    return View(fileManagement);
                }

                // تعیین مسیر ذخیره فایل بر اساس  ProductID
                string folderPath = string.Empty;

                if (fileManagement.ProductID.HasValue)
                {
                    folderPath = Path.Combine("FileManagements", "Product");

                    switch (fileManagement.FileTypeID)
                    {
                        case 1:
                            folderPath = Path.Combine(folderPath, "Images");
                            break;
                        case 2:
                            folderPath = Path.Combine(folderPath, "PDF");
                            break;
                    }
                }
                else
                {
                    folderPath = "FileManagements/General";
                }

                // ذخیره‌سازی فایل اصلی
                var result = fileManager.SaveFile(fileManagement.UploadedFile, folderPath, 2048, 157286400);

                if (!result.Success)
                {
                    await InflateFileTypes();
                    TempData["ErrorMessage"] = result.Message;
                    return View(fileManagement);
                }

                newFile.FilePath = result.Message;

                // اگر فایل تصویر باشد (FileTypeID == 1) و تصویر Thumbnail آپلود شده باشد
                if (fileManagement.FileTypeID == 1 && fileManagement.ThumbnailFile != null)
                {
                    // تعیین مسیر ذخیره‌سازی تصویر کوچک (Thumbnail)
                    string thumbnailFolderPath = Path.Combine(folderPath, "Thumbnail");
                    string thumbnailPath = Path.Combine(thumbnailFolderPath, Path.GetFileName(result.Message));

                    // ذخیره‌سازی فایل Thumbnail
                    var thumbnailResult = fileManager.SaveFile(fileManagement.ThumbnailFile, thumbnailFolderPath, 1024, 102400);
                    if (!thumbnailResult.Success)
                    {
                        await InflateFileTypes();
                        TempData["ErrorMessage"] = thumbnailResult.Message;
                        return View(fileManagement);
                    }

                    // ذخیره مسیر تصویر Thumbnail در مدل
                    newFile.ThumbnailFile = thumbnailResult.Message;
                }
            }
            else
            {
                newFile.FilePath = @"~/pics/nofile.png";
            }

            // ذخیره فایل در دیتابیس
            var op = await fileManagementRepo.Add(newFile);
            if (!op.Success)
            {
                await InflateFileTypes();
                TempData["ErrorMessage"] = op.Message;
                return RedirectToAction("Add");
            }

            if (op.Success)
            {
                TempData["SuccessMessage"] = op.Message;
            }

            if (newFile.ProductID.HasValue)
            {
                return RedirectToAction("Index", "Product");
            }

            return RedirectToAction("Index", "FileManagement");
        }

    }
}


