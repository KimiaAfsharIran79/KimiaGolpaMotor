
using DomainModel.Models;

using DomainModel.ViewModels.FileManagement;
using Framework.Common;
using Framework.Services.Messages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Framework.Repositories;
using Framework.Services;
//using Shopping.ViewModel.FileManagement;
//using Shopping.ViewModel.Security;
using System.Linq;
using System.Security.Claims;
using System.Web;

namespace GolpaMotor.Controllers.AdminSectionControllers
{
    [Authorize(Roles = "AdminSite")]

    public class FileManagementController : Controller
    {
        //private readonly IGetMessageRepository Messagerepo;
        //private readonly IFileManagementApplication fileManagementApplication;
        //private readonly IFileTypeApplication fileTypeApplication;
        //private readonly IHostEnvironment env;
        //private readonly IFileManager fileManager;
        //private readonly IProductApplication productApplication;


        //public FileManagementController(IBlogApplication blogApplication, IProductApplication productApplication, IFileManager fileManager, IHostEnvironment env, IFileTypeApplication fileTypeApplication, IGetMessageRepository Messagerepo, IFileManagementApplication fileManagementApplication)
        //{
        //    this.blogApplication = blogApplication;
        //    this.productApplication = productApplication;
        //    this.fileManager = fileManager;
        //    this.env = env;
        //    this.fileTypeApplication = fileTypeApplication;
        //    this.Messagerepo = Messagerepo;
        //    this.fileManagementApplication = fileManagementApplication;
        //}

        //public async Task InflateFileTypes()
        //{
        //    var fileTypes =await fileTypeApplication.GetAllFileType();
        //    fileTypes.Insert(0, new DomainModel.ViewModel.FileType.FileTypeListItem
        //    {
        //        FileTypeName = "انتخاب کنید",
        //        FileTypeID = -1
        //    });
        //    ViewBag.FileTypes = new SelectList(fileTypes, "FileTypeID", "FileTypeName");
        //}
        
        //public async Task<IActionResult> Index(FileManagementSearchModel sm)
        //{
        //    int? ProductID = sm.ProductID.HasValue ? sm.ProductID.Value : (int?)null;
        //    int? BlogID = sm.BlogID.HasValue ? sm.BlogID.Value : (int?)null;
            
        //    var ProductName = await productApplication.GetProductNameById(ProductID);
        //    ViewBag.ProductName = ProductName;

        //    var BlogName = await blogApplication.GetBlogNameById(BlogID);
        //    ViewBag.BlogName = BlogName;

        //    await InflateFileTypes();
        //    return View(sm);
        //}

        //public async Task<IActionResult> FileManagementListAction(FileManagementSearchModel sm)
        //{
        //    var results = await fileManagementApplication.Search(sm);
        //    return ViewComponent("FileManagementList", results);
        //}

        //[HttpPost]
        //public async Task<IActionResult> DeleteFile(int FileID, int? ProductID, int? BlogID)
        //{
        //    OperationResult op = new OperationResult();
        //    var refererUrl = Request.Headers["Referer"].ToString();

        //    if (!string.IsNullOrEmpty(refererUrl))
        //    {
        //        var queryParams = new Uri(refererUrl).Query;
        //        var productIdFromUrl = HttpUtility.ParseQueryString(queryParams).Get("ProductID");
        //        var blogIdFromUrl = HttpUtility.ParseQueryString(queryParams).Get("BlogID");

        //        ProductID = !string.IsNullOrEmpty(productIdFromUrl) ? (int?)Convert.ToInt32(productIdFromUrl) : ProductID;

        //        BlogID = !string.IsNullOrEmpty(blogIdFromUrl) ? (int?)Convert.ToInt32(blogIdFromUrl) : BlogID;

        //    }
        //    try
        //    {
        //        var fileManagement = await fileManagementApplication.Get(FileID);
        //        if (fileManagement == null || string.IsNullOrEmpty(fileManagement.FilePath) || fileManagement.FilePath.ToLower() == "~/pics/nofile.png" || fileManagement.ThumbnailFile.ToLower() == "~/pics/nofile.png")
        //        {


        //            if (ProductID.HasValue)
        //            {
        //                TempData["ErrorMessage"] = Messagerepo.GetMessage(15, 6);
        //                return RedirectToAction("Index", "FileManagement", new { ProductID = ProductID.Value });
        //            }
        //            if (BlogID.HasValue)
        //            {
        //                TempData["ErrorMessage"] = Messagerepo.GetMessage(15, 6);
        //                return RedirectToAction("Index", "FileManagement", new { BlogID = BlogID.Value });
        //            }
                 
        //            TempData["ErrorMessage"] = Messagerepo.GetMessage(15, 6);
        //            return RedirectToAction("Index", "FileManagement");
        //        }

        //        fileManager.RemoveFile(fileManagement.FilePath);
        //        fileManager.RemoveFile(fileManagement.ThumbnailFile);

        //        await fileManagementApplication.RemoveFile(FileID);


        //        if (ProductID.HasValue)
        //        {
        //            TempData["SuccessMessage"] = Messagerepo.GetMessage(15, 5);
        //            return RedirectToAction("Index", "FileManagement", new { ProductID = ProductID.Value });
        //        }

        //        if (BlogID.HasValue)
        //        {
        //            TempData["SuccessMessage"] = Messagerepo.GetMessage(15, 5);
        //            return RedirectToAction("Index", "FileManagement", new { BlogID = BlogID.Value });
        //        }

           
        //        TempData["SuccessMessage"] = Messagerepo.GetMessage(15, 5);
        //        return RedirectToAction("Index", "FileManagement");
        //    }
        //    catch (Exception ex)
        //    {
                
        //        if (ProductID.HasValue)
        //        {
        //            TempData["ErrorMessage"] = Messagerepo.GetMessage(15, 6);
        //            return RedirectToAction("Index", "FileManagement", new { ProductID = ProductID.Value });
        //        }
        //        if (BlogID.HasValue)
        //        {
        //            TempData["ErrorMessage"] = Messagerepo.GetMessage(15, 6);
        //            return RedirectToAction("Index", "FileManagement", new { BlogID = BlogID.Value });
        //        }

           
        //        TempData["ErrorMessage"] = Messagerepo.GetMessage(15, 6);
        //        return RedirectToAction("Index", "FileManagement");
        //    }
        //}

        //[HttpPost]
        //public async Task<IActionResult> Delete(int FileID, int? ProductID, int? BlogID)
        //{
        //    var specificFile = await fileManagementApplication.Get(FileID);
        //    fileManager.RemoveFile(specificFile.FilePath);

        //    var op = await fileManagementApplication.Delete(FileID);

        //    if (!op.Success)
        //    {
        //        await InflateFileTypes();
        //        TempData["ErrorMessage"] = Messagerepo.GetLogError("FileManagement", "Delete", FileID, op.Message);
        //    }
        //    if (op.Success)
        //    {
        //        TempData["SuccessMessage"] = op.Message;
        //    }

        //    if (!ProductID.HasValue)
        //    {
        //        var refererUrl = Request.Headers["Referer"].ToString();
        //        if (!string.IsNullOrEmpty(refererUrl))
        //        {
        //            var queryParams = new Uri(refererUrl).Query;
        //            var productIdFromUrl = HttpUtility.ParseQueryString(queryParams).Get("ProductID");
        //            ProductID = !string.IsNullOrEmpty(productIdFromUrl) ? (int?)Convert.ToInt32(productIdFromUrl) : null;
        //        }
        //    }

        //    if (!BlogID.HasValue)
        //    {
        //        var refererUrl = Request.Headers["Referer"].ToString();
        //        if (!string.IsNullOrEmpty(refererUrl))
        //        {
        //            var queryParams = new Uri(refererUrl).Query;
        //            var blogIdFromUrl = HttpUtility.ParseQueryString(queryParams).Get("BlogID");
        //            BlogID = !string.IsNullOrEmpty(blogIdFromUrl) ? (int?)Convert.ToInt32(blogIdFromUrl) : null;
        //        }
        //    }

        //        if (BlogID.HasValue)
        //        {
        //            return RedirectToAction("Index", "FileManagement", new { BlogID = BlogID.Value });
        //        }
        //        if (ProductID.HasValue)
        //        {
        //            return RedirectToAction("Index", "FileManagement", new { ProductID = ProductID.Value });
        //        }


        //        return RedirectToAction("Index", "FileManagement");
        //    }
        
        //public async Task<IActionResult> Update(int FileID)
        //{
        //    var file = await fileManagementApplication.Get(FileID);

        //    var fileDetails = new DomainModel.ViewModel.FileManagement.FileManagementAddEditModel
        //    {
        //        FileID = file.FileID,
        //        UploadingUserID = file.UploadingUserID,
        //        UploadDate = file.UploadDate,
        //        Alt=file.Alt,
        //        FileTypeID=file.FileTypeID,
        //        ProductID=file.ProductID,
        //        BlogID=file.BlogID,
        //        FilePath=file.FilePath,
        //        PreviousThumbnailURL=file.PreviousThumbnailURL,
        //        ThumbnailFile=file.ThumbnailFile,
        //        SortOrder=file.SortOrder,
        //        IsDefault=file.IsDefault,
        //        PreviousFileName=file.PreviousFileName,
        //        PreviousURL=file.PreviousURL,
        //    };
        //    await InflateFileTypes();
        //    return View(fileDetails);
        //}

        //[HttpPost]
        //public async Task<IActionResult> Update(DomainModel.ViewModel.FileManagement.FileManagementAddEditModel fileManagement, IFormFile UploadedFile, IFormFile UploadedThumbnailFile)
        //{
        //    var op = new OperationResult();
        //    var fileToUpdate = new FileManagementAddEditModel();

        //    // مقداردهی اولیه URL از فیلد مخفی
        //    fileManagement.FilePath = fileManagement.PreviousURL;
        //    fileManagement.ThumbnailFile = fileManagement.PreviousThumbnailURL;

        //    // چک کردن و حذف فایل قبلی در صورت نیاز
        //    const string DefaultNoFileUrl = "~/pics/nofile.png";
        //    bool hasNewFile = UploadedFile != null && UploadedFile.Length > 0;

        //    if (hasNewFile)
        //    {
        //        // دریافت فرمت‌های مجاز بر اساس FileTypeID
        //        var validExtensions = fileManager.GetValidFileExtensions(fileManagement.FileTypeID);

        //        // بررسی پسوند فایل
        //        var fileExtension = Path.GetExtension(UploadedFile.FileName).ToLower();
        //        if (!validExtensions.Contains(fileExtension))
        //        {
        //            await InflateFileTypes();
        //            TempData["ErrorMessage"] = Messagerepo.GetMessage(15, 21);
        //            return View(fileManagement);
        //        }

        //        // حذف فایل قبلی
        //        if (!string.IsNullOrEmpty(fileManagement.FilePath) && fileManagement.FilePath.ToLower() != DefaultNoFileUrl.ToLower())
        //        {
        //            fileManager.RemoveFile(fileManagement.FilePath);
        //        }

        //        // تعیین مسیر ذخیره‌سازی فایل بر اساس نوع فایل و اینکه بلاگ است یا محصول
        //        string folderPath = string.Empty;

        //        if (fileManagement.FileTypeID == 1)  // تصویر
        //        {
        //            if (fileManagement.ProductID > 0)
        //                folderPath = Path.Combine("FileManagements", "Product", "Images");
        //            else if (fileManagement.BlogID > 0)
        //                folderPath = Path.Combine("FileManagements", "Blog", "Images");
        //        }
        //        else if (fileManagement.FileTypeID == 2)  // صوت
        //        {
        //            if (fileManagement.ProductID > 0)
        //                folderPath = Path.Combine("FileManagements", "Product", "Voices");
        //            else if (fileManagement.BlogID > 0)
        //                folderPath = Path.Combine("FileManagements", "Blog", "Voices");
        //        }
        //        else if (fileManagement.FileTypeID == 3)  // پی دی اف
        //        {
        //            if (fileManagement.ProductID > 0)
        //                folderPath = Path.Combine("FileManagements", "Product", "PDF");
        //            else if (fileManagement.BlogID > 0)
        //                folderPath = Path.Combine("FileManagements", "Blog", "PDF");
        //        }
        //        else if (fileManagement.FileTypeID == 4)  // فیلم
        //        {
        //            if (fileManagement.ProductID > 0)
        //                folderPath = Path.Combine("FileManagements", "Product", "Movies");
        //            else if (fileManagement.BlogID > 0)
        //                folderPath = Path.Combine("FileManagements", "Blog", "Movies");
        //        }

        //        // ذخیره‌سازی فایل جدید
        //        op = fileManager.SaveFile(UploadedFile, folderPath, 2048, 157286400);  // 2048KB - 157MB
        //        if (!op.Success)
        //        {
        //            await InflateFileTypes();
        //            TempData["ErrorMessage"] = Messagerepo.GetLogError("FileManagement", "Update", fileManagement.FileID, op.Message);
        //            return View(fileManagement);
        //        }

        //        fileToUpdate.FilePath = op.Message;
        //    }
        //    else
        //    {
        //        fileToUpdate.FilePath = fileManagement.PreviousURL;
        //    }

        //    // ذخیره Thumbnail
        //    if (UploadedThumbnailFile != null)
        //    {
        //        string thumbnailFolderPath = string.Empty;

        //        if (fileManagement.FileTypeID == 1)  // برای فایل‌های تصویر
        //        {
        //            if (fileManagement.ProductID > 0)
        //                thumbnailFolderPath = Path.Combine("FileManagements", "Product", "Images", "Thumbnail");
        //            else if (fileManagement.BlogID > 0)
        //                thumbnailFolderPath = Path.Combine("FileManagements", "Blog", "Images", "Thumbnail");
        //        }

        //        // حذف تصویر Thumbnail قبلی
        //        if (!string.IsNullOrEmpty(fileManagement.ThumbnailFile) && fileManagement.ThumbnailFile.ToLower() != DefaultNoFileUrl.ToLower())
        //        {
        //            fileManager.RemoveFile(fileManagement.ThumbnailFile);
        //        }

        //        // ایجاد دایرکتوری اگر وجود نداشت
        //        if (!Directory.Exists(thumbnailFolderPath))
        //        {
        //            Directory.CreateDirectory(thumbnailFolderPath);
        //        }

        //        // ذخیره تصویر Thumbnail
        //        op = fileManager.SaveFile(UploadedThumbnailFile, thumbnailFolderPath, 1024, 102400);  // 1MB - 100KB
        //        if (!op.Success)
        //        {
        //            await InflateFileTypes();
        //            TempData["ErrorMessage"] = Messagerepo.GetLogError("FileManagement", "Update Thumbnail", fileManagement.FileID, op.Message);
        //            return View(fileManagement);
        //        }

        //        fileToUpdate.ThumbnailFile = op.Message;
        //    }
        //    else
        //    {
        //        fileToUpdate.ThumbnailFile = fileManagement.PreviousThumbnailURL;
        //    }

        //    var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
        //    if (userIdClaim == null)
        //    {
        //        await InflateFileTypes();
        //        TempData["ErrorMessage"] = Messagerepo.GetMessage(9, 4);
        //        return View(fileManagement);
        //    }

        //    int registeringUserId = int.Parse(userIdClaim.Value);
        //    bool isAdmin = User.IsInRole("AdminSite");

        //    fileToUpdate.FileID = fileManagement.FileID;
        //    fileToUpdate.UploadingUserID = registeringUserId;
        //    fileToUpdate.FileTypeID = fileManagement.FileTypeID;
        //    fileToUpdate.ProductID = fileManagement.ProductID;
        //    fileToUpdate.BlogID = fileManagement.BlogID;
        //    fileToUpdate.Alt = fileManagement.Alt;
        //    fileToUpdate.SortOrder = fileManagement.SortOrder;
        //    fileToUpdate.IsDefault = fileManagement.IsDefault;

        //    // ** بررسی و حذف تصویر پیش‌فرض از Product یا Blog در صورت نیاز **
        //    if (fileManagement.IsDefault)
        //    {
        //        if (fileManagement.ProductID > 0)
        //        {
        //            await fileManagementApplication.UpdateDefaultImageForProduct(fileManagement.ProductID.Value, fileToUpdate.FilePath);
        //        }
        //        else if (fileManagement.BlogID > 0)
        //        {
        //            await fileManagementApplication.UpdateDefaultFileForBlog(fileManagement.BlogID.Value, fileToUpdate.FilePath);
        //        }
        //    }
        //    else
        //    {
        //        if (fileManagement.ProductID > 0)
        //        {
        //            await fileManagementApplication.UpdateDefaultFileForProduct(fileManagement.ProductID.Value, DefaultNoFileUrl);
        //        }
        //        else if (fileManagement.BlogID > 0)
        //        {
        //            await fileManagementApplication.UpdateDefaultImageForBlog(fileManagement.BlogID.Value, DefaultNoFileUrl);
        //        }
        //    }

        //    // به‌روزرسانی فایل در دیتابیس
        //    op = await fileManagementApplication.Update(fileToUpdate);

        //    if (!op.Success)
        //    {
        //        await InflateFileTypes();
        //        TempData["ErrorMessage"] = Messagerepo.GetLogError("FileManagement", "Update", fileManagement.FileID, op.Message);
        //    }
        //    else
        //    {
        //        TempData["SuccessMessage"] = op.Message;
        //    }

        //    string redirectUrl = TempData["RedirectUrl"]?.ToString() ?? "/FileManagement/Index";

        //    return Redirect(redirectUrl);
        //}

        //public async Task<IActionResult> Add(int? ProductID,int BlogID)
        //{
        //    await InflateFileTypes();
        //    return View();
        //}

        //[HttpPost]
        //public async Task<IActionResult> Add(FileManagementAddEditViewModel fileManagement)
        //{
        //    var newFile = new FileManagementAddEditModel();

        //    var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
        //    if (userIdClaim == null)
        //    {
        //        await InflateFileTypes();
        //        TempData["ErrorMessage"] = Messagerepo.GetMessage(9, 4);
        //        return View(fileManagement);
        //    }

        //    int registeringUserId = int.Parse(userIdClaim.Value);
        //    bool isAdmin = User.IsInRole("AdminSite");
        //    newFile.FileID = fileManagement.FileID;
        //    newFile.UploadingUserID = registeringUserId;
        //    newFile.UploadDate = fileManagement.UploadDate;
        //    newFile.FileTypeID = fileManagement.FileTypeID;
        //    newFile.Alt = fileManagement.Alt;
        //    newFile.SortOrder = fileManagement.SortOrder;
        //    newFile.IsDefault = fileManagement.IsDefault;

        //    var refererUrl = Request.Headers["Referer"].ToString();

        //    if (!string.IsNullOrEmpty(refererUrl) && refererUrl.Contains("Product"))
        //    {
        //        var queryParams = new Uri(refererUrl).Query;
        //        var productIdFromUrl = HttpUtility.ParseQueryString(queryParams).Get("ProductID");
        //    }
        //    newFile.ProductID = fileManagement.ProductID;

        //    if (!string.IsNullOrEmpty(refererUrl) && refererUrl.Contains("Blog"))
        //    {
        //        var queryParams = new Uri(refererUrl).Query;
        //        var productIdFromUrl = HttpUtility.ParseQueryString(queryParams).Get("BlogID");
        //    }
        //    newFile.BlogID = fileManagement.BlogID;

        //    if (fileManagement.UploadedFile != null)
        //    {
        //        // دریافت فرمت‌های مجاز بر اساس FileTypeID
        //        var validExtensions = fileManager.GetValidFileExtensions(fileManagement.FileTypeID);

        //        // بررسی پسوند فایل
        //        var fileExtension = Path.GetExtension(fileManagement.UploadedFile.FileName).ToLower();
        //        if (!validExtensions.Contains(fileExtension))
        //        {
        //            await InflateFileTypes();
        //            TempData["ErrorMessage"] = Messagerepo.GetMessage(15, 21);
        //            return View(fileManagement);
        //        }

        //        // تعیین مسیر ذخیره فایل بر اساس BlogID یا ProductID
        //        string folderPath = string.Empty;

        //        if (fileManagement.BlogID.HasValue)
        //        {
        //            folderPath = Path.Combine("FileManagements", "Blog");

        //            switch (fileManagement.FileTypeID)
        //            {
        //                case 1:
        //                    folderPath = Path.Combine(folderPath, "Images");
        //                    break;
        //                case 2:
        //                    folderPath = Path.Combine(folderPath, "Voices");
        //                    break;
        //                case 3:
        //                    folderPath = Path.Combine(folderPath, "PDF");
        //                    break;
        //                case 4:
        //                    folderPath = Path.Combine(folderPath, "Movies");
        //                    break;
        //            }
        //        }
        //        else if (fileManagement.ProductID.HasValue)
        //        {
        //            folderPath = Path.Combine("FileManagements", "Product");

        //            switch (fileManagement.FileTypeID)
        //            {
        //                case 1:
        //                    folderPath = Path.Combine(folderPath, "Images");
        //                    break;
        //                case 2:
        //                    folderPath = Path.Combine(folderPath, "Voices");
        //                    break;
        //                case 3:
        //                    folderPath = Path.Combine(folderPath, "PDF");
        //                    break;
        //                case 4:
        //                    folderPath = Path.Combine(folderPath, "Movies");
        //                    break;
        //            }
        //        }
        //        else
        //        {
        //            folderPath = "FileManagements/General";
        //        }

        //        // ذخیره‌سازی فایل اصلی
        //        var result = fileManager.SaveFile(fileManagement.UploadedFile, folderPath, 2048, 157286400);

        //        if (!result.Success)
        //        {
        //            await InflateFileTypes();
        //            TempData["ErrorMessage"] = Messagerepo.GetLogError("FileManager", "Add", fileManagement.FileID, result.Message);
        //            return View(fileManagement);
        //        }

        //        newFile.FilePath = result.Message;

        //        // اگر فایل تصویر باشد (FileTypeID == 1) و تصویر Thumbnail آپلود شده باشد
        //        if (fileManagement.FileTypeID == 1 && fileManagement.ThumbnailFile != null)
        //        {
        //            // تعیین مسیر ذخیره‌سازی تصویر کوچک (Thumbnail)
        //            string thumbnailFolderPath = Path.Combine(folderPath, "Thumbnail");
        //            string thumbnailPath = Path.Combine(thumbnailFolderPath, Path.GetFileName(result.Message));

        //            // ذخیره‌سازی فایل Thumbnail
        //            var thumbnailResult = fileManager.SaveFile(fileManagement.ThumbnailFile, thumbnailFolderPath, 1024, 102400);
        //            if (!thumbnailResult.Success)
        //            {
        //                await InflateFileTypes();
        //                TempData["ErrorMessage"] = Messagerepo.GetLogError("FileManager", "Add", fileManagement.FileID, thumbnailResult.Message);
        //                return View(fileManagement);
        //            }

        //            // ذخیره مسیر تصویر Thumbnail در مدل
        //            newFile.ThumbnailFile = thumbnailResult.Message;
        //        }
        //    }
        //    else
        //    {
        //        newFile.FilePath = @"~/pics/nofile.png";
        //    }

        //    // ذخیره فایل در دیتابیس
        //    var op = await fileManagementApplication.Add(newFile);
        //    if (!op.Success)
        //    {
        //        await InflateFileTypes();
        //        TempData["ErrorMessage"] = Messagerepo.GetLogError("FileManagement", "Add", fileManagement.FileID, op.Message);
        //        return RedirectToAction("Add");
        //    }

        //    if (op.Success)
        //    {
        //        TempData["SuccessMessage"] = op.Message;
        //    }

        //    if (newFile.ProductID.HasValue)
        //    {
        //        return RedirectToAction("Index", "Product");
        //    }
        //    else if (newFile.BlogID.HasValue)
        //    {
        //        return RedirectToAction("Index", "Blog");
        //    }

        //    return RedirectToAction("Index", "FileManagement");
        //}

    }
}


