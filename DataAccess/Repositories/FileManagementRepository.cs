using DataAccess.Services;
using DomainModel.Models;
using DomainModel.ViewModels.FileManagement;
//using DomainModel.ViewModels.Product;
using Framework.Common;
using Framework.Repository;
using Framework.Services;
using Framework.Services.Messages;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace DataAccess.Repositories
{
    public class FileManagementRepository : IFileManagementRepository
    {
        private readonly GolpaMotorDbContext db;
        private readonly IGetMessageRepository MessageRepo;

        public FileManagementRepository(GolpaMotorDbContext db, IGetMessageRepository MessageRepo)
        {
            this.db = db;
            this.MessageRepo = MessageRepo;
        }

        public FileManagement ToDBModel(FileManagementAddEditModel model)
        {
            return new FileManagement
            {
                Alt = model.Alt,
                FileID = model.FileID,
                FilePath = model.FilePath,
                ThumbnailFile = model.ThumbnailFile,
                FileTypeID = model.FileTypeID,
                IsDefault = model.IsDefault,
                ProductID = model.ProductID,
                SortOrder = model.SortOrder,
                UploadDate =DateTime.Now,
                //UploadingUserID = model.UploadingUserID,
            };
        }

        public FileManagementAddEditModel ToViewModel(FileManagement model)
        {
            return new FileManagementAddEditModel
            {
                Alt = model.Alt,
                FileID = model.FileID,
                FilePath = model.FilePath,
                ThumbnailFile = model.ThumbnailFile,
                FileTypeID = model.FileTypeID,
                IsDefault = model.IsDefault,
                ProductID = model.ProductID,
                //SortOrder = model.SortOrder,
                UploadDate = model.UploadDate,
                //UploadingUserID = model.UploadingUserID,
            };
        }

        public async Task<OperationResult> Add(FileManagementAddEditModel model)
        {
            var op = new OperationResult("Add");
            var file = ToDBModel(model);
            try
            {
                db.FileManagements.Add(file);
                await db.SaveChangesAsync();
                return op.ToSuccess(MessageRepo.GetMessage(15, 2));

            }
            catch (Exception ex)
            {
                return op.ToFailed(MessageRepo.GetMessage(15, 3));
            }
        }

        public async Task UnsetDefaultFileForProduct(int ProductID)
        {
            var existingDefaultFile = await db.FileManagements
                .FirstOrDefaultAsync(f => f.ProductID == ProductID && f.IsDefault);
            if (existingDefaultFile != null)
            {
                await db.SaveChangesAsync();
            }
        }

        public async Task UpdateDefaultFileForProduct(int ProductID, string newDefaultFilePath)
        {

            var product = await db.Products.FirstOrDefaultAsync(p => p.ProductID == ProductID);
            if (product != null)
            {
                product.ImageUrl = newDefaultFilePath;
                await db.SaveChangesAsync();
            }
        }

        

      

        public async Task<OperationResult> Delete(int FileID)
        {
            var op = new OperationResult("Delete");
            var file = await db.FileManagements.FirstOrDefaultAsync(x => x.FileID == FileID);
            try
            {
                db.FileManagements.Remove(file);
                await db.SaveChangesAsync();
                return op.ToSuccess(MessageRepo.GetMessage(15, 5)); 
            }
            catch (Exception ex)
            {
                return op.ToFailed(MessageRepo.GetMessage(15, 6));
            }
        }

        public async Task UpdateDefaultImageForProduct(int ProductID, string defaultImagePath)
        {
            var product = await db.Products.FirstOrDefaultAsync(p => p.ProductID == ProductID);
            if (product != null)
            {
                product.ImageUrl = defaultImagePath;
                await db.SaveChangesAsync();
            }
        }

   

        //public async Task<List<FileManagementListItem>> GetAll()
        //{
        //    var fileManagements = await (
        //        from f in db.FileManagements
        //        join p in db.Products on f.ProductID equals p.ProductID into productJoin
        //        from p in productJoin.DefaultIfEmpty() // اگر محصول مرتبط وجود نداشت
        //        join ft in db.FileTypes on f.FileTypeID equals ft.FileTypeID
        //        select new
        //        {
        //            f.FileID,
        //            f.FilePath,
        //            f.IsDefault,
        //            f.FileTypeID,
        //            ft.FileTypeName,
        //            ProductName = p != null ? p.ProductName : "این فایل متعلق به محصول نیست.",
        //        }
        //    ).ToListAsync();
            
        //    if (!fileManagements.Any())
        //        return new List<FileManagementListItem>();

        //    var result = fileManagements.Select(f => new FileManagementListItem
        //    {
        //        FileID = f.FileID,
        //        FilePath = f.FilePath,
        //        FileTypeName = f.FileTypeName,
        //        FileTypeID= f.FileTypeID,
        //        IsDefault = f.IsDefault,
        //        ProductName = f.ProductName,
        //    }).ToList();

        //    return result;
        //}

        public async Task<OperationResult> RemoveFile(int FileID)
        {
            var op = new OperationResult("RemoveFile");
            var file = await db.FileManagements.FirstOrDefaultAsync(f => f.FileID == FileID);
            if (file == null)
            {
                return op.ToFailed(MessageRepo.GetMessage(15, 4));
            }
            if (file != null && file.FilePath != string.Empty && file.FilePath.ToLower() != "~/pics/noimage.jpg"|| file.FilePath.ToLower() != "~/pics/nofile.png")
            {
                file.FilePath= "~/pics/nofile.png";
                file.ThumbnailFile= "~/pics/nofile.png";
                db.SaveChanges();
                return op.ToSuccess(MessageRepo.GetMessage(15, 16));
            }
            return op.ToFailed(MessageRepo.GetMessage(15, 17));
        }

        
        public async Task UpdateProductDefaultImage(int ProductID, string defaultImagePath)
        {
            var product = await db.Products.FirstOrDefaultAsync(p => p.ProductID == ProductID);
            if (product != null)
            {
                product.ImageUrl = defaultImagePath;
                await db.SaveChangesAsync();
            }
        }

        public async Task<FileManagementAddEditModel> Get(int FileID)
        {
            var file = await db.FileManagements.AsNoTracking().FirstOrDefaultAsync(x => x.FileID == FileID);
            return ToViewModel(file);
        }

        public async Task<FileManagement> GetDefaultFileForProduct(int ProductID)
        {
            return await db.FileManagements.AsNoTracking().FirstOrDefaultAsync(f => f.ProductID == ProductID && f.IsDefault);
        }

        public async Task<FileManagementListComplex> Search(FileManagementSearchModel searchModel)
        {
            var result = new FileManagementListComplex();
            var query = db.FileManagements.AsQueryable();

            if (!string.IsNullOrEmpty(searchModel.ProductName))
            {
                query = query.Where(x => x.Product.ProductName.Contains(searchModel.ProductName));
            }
            if (searchModel.FileID > 0)
            {
                query = query.Where(f => f.FileID == searchModel.FileID);
            }

            if (searchModel.FileTypeID.HasValue)
            {
                query = query.Where(f => f.FileTypeID == searchModel.FileTypeID.Value);
            }

            if (searchModel.ProductID.HasValue)
            {
                query = query.Where(f => f.ProductID == searchModel.ProductID.Value);
            }
            if (searchModel.IsDefault.HasValue)
            {
                query = query.Where(x => x.IsDefault == searchModel.IsDefault.Value);
            }

            result.sm = searchModel;
            result.sm.RecordCount = await query.CountAsync();

            result.FileManagementList = await query
                .OrderByDescending(f => f.ProductID)
                .Skip(searchModel.PageSize * searchModel.PageIndex)
                .Take(searchModel.PageSize)
                .Select(f => new FileManagementListItem
                {
                    FileID = f.FileID,
                    FilePath = f.FilePath,
                    FileTypeName = f.FileType.FileTypeName,
                    FileTypeID = f.FileTypeID,
                    IsDefault = f.IsDefault,
                    ThumbnailPath=f.ThumbnailFile,
                    
                    ProductName = f.ProductID != null ? f.Product.ProductName : "این فایل متعلق به محصول نیست",

                })
                .ToListAsync();
            return result;
        }

        public async Task<OperationResult> Update(FileManagementAddEditModel model)
        {
            var op = new OperationResult("Update");
            var f = ToDBModel(model);
            var previousRegistrationDate = f.UploadDate;

            if (f == null)
            {
                return op.ToFailed(MessageRepo.GetMessage(15, 4));
            }
            try
            {
                var existingFile = await db.FileManagements.FirstOrDefaultAsync(c => c.FileID == model.FileID);
                if (existingFile == null)
                {
                    return op.ToFailed(MessageRepo.GetMessage(15, 4));
                }

                // بررسی و تنظیم تاریخ UploadDate به یک تاریخ معتبر اگر نیاز باشد
                if (previousRegistrationDate < new DateTime(1753, 1, 1))
                {
                    previousRegistrationDate = new DateTime(1753, 1, 1); // تنظیم به تاریخ معتبر
                }

                // استفاده از SetValues برای به روزرسانی سایر فیلدها
                db.Entry(existingFile).CurrentValues.SetValues(f);

                // بازگرداندن تاریخ قبلی به UploadDate
                existingFile.UploadDate = previousRegistrationDate;

                await db.SaveChangesAsync();
                return op.ToSuccess(MessageRepo.GetMessage(15, 7));
            }
            catch (Exception ex)
            {
                return op.ToFailed(MessageRepo.GetMessage(15, 8));
            }
        }

        public Task<List<FileManagementListItem>> GetAll()
        {
            throw new NotImplementedException();
        }
    }
}
