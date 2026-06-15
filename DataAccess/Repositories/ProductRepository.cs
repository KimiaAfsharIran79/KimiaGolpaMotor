using DataAccess.Services;
using DomainModel.Models;
using DomainModel.ViewModels.FileManagement;
using DomainModel.ViewModels.Product;
using Framework.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DataAccess.Repositories
{
    public class ProductRepository : IProductRepository
    {

        private readonly GolpaMotorDbContext db;

        public ProductRepository(GolpaMotorDbContext db)
        {
            this.db = db;
        }
        private Product ToDbModel(ProductAddEditModel product)
        {
            return new Product
            {
                ProductName = product.ProductName,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                ProductPoint = product.ProductPoint,
                IsAvailable = product.IsAvailable,
                IsDeleted = false,
                //CreatedDate = DateTime.Now
            };
        }
        private ProductAddEditModel ToViewModel(Product product)
        {
            return new ProductAddEditModel
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                ProductPoint = product.ProductPoint,
                IsAvailable = product.IsAvailable
            };
        }

        public async Task<OperationResult> Add(ProductAddEditModel product)
        {
            var op = new OperationResult("Add Product");

            try
            {
                var p = ToDbModel(product);

                db.Products.Add(p);
                await db.SaveChangesAsync();

                return op.ToSuccess("محصول با موفقیت اضافه شد", p.ProductID);
            }
            catch (Exception ex)
            {
                return op.ToFailed("خطا در ثبت محصول: " + ex.Message);
            }
        }

        public async Task<OperationResult> Update(ProductAddEditModel product)
        {
            var op = new OperationResult("Update Product");

            if (product.ProductID <= 0)
                return op.ToFailed("شناسه نامعتبر است");

            try
            {
                var prod = await db.Products.FirstOrDefaultAsync(x => x.ProductID == product.ProductID && !x.IsDeleted);

                if (prod == null)
                    return op.ToFailed("محصول پیدا نشد");

                prod.ProductName = product.ProductName;
                prod.Description = product.Description;
                prod.ImageUrl = product.ImageUrl; //فقط FileName ذخیره می‌شود (نه path کامل)               
                prod.ProductPoint = product.ProductPoint;
                prod.IsAvailable = product.IsAvailable;

                await db.SaveChangesAsync();

                return op.ToSuccess("محصول با موفقیت ویرایش شد");
            }
            catch (Exception ex)
            {
                return op.ToFailed("خطا در ویرایش محصول: " + ex.Message);
            }
        }

        public async Task<OperationResult> Delete(long productID)
        {
            var op = new OperationResult("Delete Product");

            try
            {
                var product = await db.Products
                    .FirstOrDefaultAsync(x => x.ProductID == productID);

                if (product == null || product.IsDeleted)
                    return op.ToFailed("محصول پیدا نشد");

                product.IsDeleted = true;

                await db.SaveChangesAsync();

                return op.ToSuccess("محصول با موفقیت حذف شد");
            }
            catch (Exception ex)
            {
                return op.ToFailed("خطا در حذف محصول: " + ex.Message);
            }
        }
        
        public async Task<ProductAddEditModel?> Get(long productID)
        {
            var product = await db.Products.FirstOrDefaultAsync(x => x.ProductID == productID && !x.IsDeleted);

            if (product == null)
                return null;

            return ToViewModel(product);
        }
        public async Task<List<ProductListItem>> GetAll()
        {
            return await db.Products.Where(x => !x.IsDeleted).Select(x => new ProductListItem
                {
                    ProductID = x.ProductID,
                    ProductName = x.ProductName,
                    ImageUrl = x.ImageUrl ?? string.Empty,
                    ProductPoint = x.ProductPoint,
                    IsAvailable = x.IsAvailable
                })
                .ToListAsync();
        }

        public async Task<ProductDetailsModel?> GetDetails(long productID)
        {
            var product = await db.Products
                .Include(x => x.WarrantyCards)
                .FirstOrDefaultAsync(x => x.ProductID == productID && !x.IsDeleted);

            if (product == null)
                return null;

            return new ProductDetailsModel
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Description = product.Description,
                ImageUrl = product.ImageUrl,
                ProductPoint = product.ProductPoint,
                IsAvailable = product.IsAvailable,
                WarrantyCount = product.WarrantyCards.Count
            };
        }

        public async Task<bool> Exists(long id)
        {
            return await db.Products.AnyAsync(x => x.ProductID == id && !x.IsDeleted);
        }

        public async Task<ProductListComplexModel> Search(ProductSearchModel searchModel)
        {
            var result = new ProductListComplexModel();

            // 1. شروع Query
            var query = db.Products.AsQueryable();

            // 2. Soft Delete (خیلی مهم - همیشه اعمال شود)
            query = query.Where(x => !x.IsDeleted);

            // 3. فیلتر ProductID (اگر ارسال شده)
            if (searchModel.ProductID > 0)
            {
                query = query.Where(p => p.ProductID == searchModel.ProductID);
            }

            // 4. فیلتر نام محصول
            if (!string.IsNullOrWhiteSpace(searchModel.ProductName))
            {
                query = query.Where(p => p.ProductName.Contains(searchModel.ProductName));
            }

            // 5. اگر خواستی فیلتر وضعیت فعال/غیرفعال
            if (searchModel.IsAvailable.HasValue)
            {
                query = query.Where(p => p.IsAvailable == searchModel.IsAvailable.Value);
            }

            // 6. Count کل رکوردها (قبل از paging)
            var totalCount = await query.CountAsync();

            // 7. اصلاح PageIndex (جلوگیری از خطا)
            var pageIndex = searchModel.PageIndex < 0 ? 0 : searchModel.PageIndex;
            var pageSize = searchModel.PageSize <= 0 ? 10 : searchModel.PageSize;

            // 8. گرفتن دیتا با Paging
            var list = await query
                .OrderByDescending(p => p.ProductID)
                .Skip(pageIndex * pageSize)
                .Take(pageSize)
                .Select(product => new ProductListItem
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    ProductPoint = product.ProductPoint,
                    IsAvailable = product.IsAvailable,
                    ImageUrl = product.ImageUrl
                })
                .ToListAsync();

            // 9. خروجی نهایی
            result.sm = searchModel;
            result.sm.RecordCount = totalCount;
            result.productList = list;

            return result;
        }

        public async Task RemoveImage(long productID)
        {
            var product = await db.Products
                .FirstOrDefaultAsync(x => x.ProductID == productID);

            if (product != null)
            {
                product.ImageUrl = null;
                await db.SaveChangesAsync();
            }
        }

        //آراد
        public async Task<string> GetProductNameById(long? productID)
        {
            var Product = await db.Products
                         .Where(f => f.ProductID == productID)
                         .FirstOrDefaultAsync();

            if (Product != null)
            {
                return Product.ProductName;
            }

            return "نام محصول یافت نشد!";
        }

        public async Task<List<ProductListItem>> GetAllProducts()
        {
            var products = await db.Products
                .Select(p => new ProductListItem
                {
                    ProductID = p.ProductID,
                    ProductName = p.ProductName,
                    ProductPoint = p.ProductPoint,
                    IsAvailable = p.IsAvailable,
                    ImageUrl = p.ImageUrl
                }).ToListAsync();
            return products;
        }

        public async Task<List<FileManagementListItem>> GetProductFiles(long ProductID)
        {
            var productFiles = await (
                from fm in db.FileManagements.AsNoTracking()
                join ft in db.FileTypes.AsNoTracking() on fm.FileTypeID equals ft.FileTypeID
                join p in db.Products.AsNoTracking() on fm.ProductID equals p.ProductID into productJoin
                from p in productJoin.DefaultIfEmpty()
                where fm.ProductID == ProductID
                select new FileManagementListItem
                {
                    FileID = fm.FileID,
                    FilePath = fm.FilePath,
                    FileTypeName = ft.FileTypeName,
                    ProductName = p != null ? p.ProductName : "این فایل متعلق به محصول نیست.",
                    IsDefault = fm.IsDefault,
                }
            ).ToListAsync();

            return productFiles;
        }

        public async Task<OperationResult> UpdateFilePath(int fileId, string newPath)
        {
            var op = new OperationResult("UpdateProductFilePath");
            try
            {
                var file = await db.FileManagements.FirstOrDefaultAsync(f => f.FileID == fileId);
                if (file == null)
                {
                    return op.ToFailed("File cant be updated");
                }

                file.FilePath = newPath;
                await db.SaveChangesAsync();
                return op.ToSuccess("File path updated successfully");
            }
            catch (Exception ex)
            {
                return op.ToFailed(("update operation failed") + ex.Message);
            }
        }

        public async Task<OperationResult> DeleteFilesByProductID(long ProductID)
        {
            var op = new OperationResult("DeleteFilesByProductID");

            try
            {
                var files = await db.FileManagements
                    .Where(f => f.ProductID == ProductID && f.FilePath.ToLower() != "~/pics/nofile.png")
                    .ToListAsync();

                if (!files.Any())
                {
                    return op.ToFailed("Delete operation failed");
                }

                db.FileManagements.RemoveRange(files);
                await db.SaveChangesAsync();

                return op.ToSuccess("Removed all files successfully");
            }
            catch (Exception ex)
            {
                return op.ToFailed(("Error happened:") + ex.Message);
            }
        }

        public async Task<OperationResult> RemoveProductDefaultFile(long ProductID)
        {
            var op = new OperationResult("RemoveProductDefaultFile");

            var product = await db.Products.FirstOrDefaultAsync(p => p.ProductID == ProductID);
            if (product == null)
            {
                return op.ToFailed("Product cant be found");
            }

            try
            {
                product.ImageUrl = "~/pics/nofile.png";
                await db.SaveChangesAsync();
                return op.ToSuccess("File removed successfully");
            }
            catch (Exception ex)
            {
                return op.ToFailed(("File cant be removed") + ex.Message);
            }
        }

        public async Task<bool> IsProductDeleted(long productID)
        {
            return await db.Products
              .Where(p => p.ProductID == productID)
              .Select(p => p.IsDeleted)
              .FirstOrDefaultAsync();
        }


        

        //public async Task<ProductListComplex> Search(ProductSearchModel searchModel)
        //{
        //    var result = new ProductListComplex();
        //    var query = db.Products.AsQueryable();

        //    if (searchModel.ProductID > 0)
        //    {
        //        query = query.Where(p => p.ProductID == searchModel.ProductID);
        //    }
        //    if (!string.IsNullOrEmpty(searchModel.ProductName))
        //    {
        //        query = query.Where(p => p.ProductName.Contains(searchModel.ProductName));
        //    }

        //    if (searchModel.IsDeleted.HasValue)
        //    {
        //        query = query.Where(x => x.IsDeleted == searchModel.IsDeleted.Value);
        //    }
        //    result.sm = searchModel;
        //    result.sm.RecordCount = await query.CountAsync();

        //    result.productList = await query
        //        .OrderByDescending(product => product.ProductID)
        //        .Skip(searchModel.PageSize * searchModel.PageIndex)
        //        .Take(searchModel.PageSize)
        //        .Select(product => new ProductListItem
        //        {
        //            ProductID = product.ProductID,
        //            ProductName = product.ProductName,
        //            ProductPoint = product.ProductPoint,
        //            IsAvailable = product.IsAvailable,
        //            ImageUrl = product.ImageUrl
        //        })
        //        .ToListAsync();

        //    return result;
        //}

        public async Task<List<ProductListItem>> SearchProducts(ProductSearchModel searchModel)
        {
            var query = db.Products.AsQueryable();

            if (!string.IsNullOrEmpty(searchModel.ProductName))
            {
                query = query.Where(p => p.ProductName.Contains(searchModel.ProductName));
            }

            var result = await query.Select(p => new ProductListItem
            {
                ProductID = p.ProductID,
                ProductName = p.ProductName,
                ProductPoint = p.ProductPoint,
                IsAvailable = p.IsAvailable,
                ImageUrl = p.ImageUrl
            }).ToListAsync();

            return result;
        }
        
    }
}
