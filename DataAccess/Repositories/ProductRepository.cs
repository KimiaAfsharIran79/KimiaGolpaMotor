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

        public ProductRepository(GolpaMotorDbContext _db)
        {
            this.db = _db;
        }

        public Product ToDBModel(ProductAddEditModel model)
        {
            return new Product
            {
                ImageUrl = model.ImageUrl,
                Description = model.Description,
                ProductPoint = model.ProductPoint,
                ProductName = model.ProductName,
                IsDeleted = model.IsDeleted,
                IsAvailable = model.IsAvailable,

            };
        }

        public ProductAddEditModel ToViewModel(Product model)
        {
            return new ProductAddEditModel
            {
                ProductID = model.ProductID,
                ImageUrl = model.ImageUrl,
                Description = model.Description,
                ProductPoint = model.ProductPoint,
                ProductName = model.ProductName,
                IsDeleted = model.IsDeleted,
                IsAvailable = model.IsAvailable,
            };
        }

        public async Task<OperationResult> Add(ProductAddEditModel model)
        {
            var op = new OperationResult("AddProduct");
            try
            {

                var product = ToDBModel(model);
                db.Products.Add(product);

                await db.SaveChangesAsync();

                long productID = product.ProductID;

                return op.ToSuccess("Product added succsessfully");

            }
            catch (Exception ex)
            {
                return op.ToFailed(("Error Happened") + ex.Message);
            }
        }

        public async Task<OperationResult> Delete(long productID)
        {
            var op = new OperationResult("DeleteProduct");

            try
            {
                var product = await db.Products.FirstOrDefaultAsync(p => p.ProductID == productID);
                db.Products.Remove(product);
                product.IsDeleted = true;
                await db.SaveChangesAsync();

                return op.ToSuccess("product deleted successfully");
            }
            catch (Exception ex)
            {
                return op.ToFailed(("Product Cant be deleted")+ex.Message);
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
                return op.ToFailed(("Error happened:")+ex.Message);
            }
        }

        public async Task<ProductAddEditModel> Get(long ProductID)
        {
            var product = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.ProductID == ProductID);
            return ToViewModel(product);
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
            var productFiles = await(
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

        public async Task<bool> IsProductDeleted(long productID)
        {
            return await db.Products
              .Where(p => p.ProductID == productID)
              .Select(p => p.IsDeleted)
              .FirstOrDefaultAsync();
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
                return op.ToFailed(("File cant be removed")+ex.Message);
            }
        }

        public async Task<ProductListComplex> Search(ProductSearchModel searchModel)
        {
            var result = new ProductListComplex();
            var query = db.Products.AsQueryable();

            if (searchModel.ProductID > 0)
            {
                query = query.Where(p => p.ProductID == searchModel.ProductID);
            }
            if (!string.IsNullOrEmpty(searchModel.ProductName))
            {
                query = query.Where(p => p.ProductName.Contains(searchModel.ProductName));
            }

            if (searchModel.IsDeleted.HasValue)
            {
                query = query.Where(x => x.IsDeleted == searchModel.IsDeleted.Value);
            }
            result.sm = searchModel;
            result.sm.RecordCount = await query.CountAsync();

            result.productList = await query
                .OrderByDescending(product => product.ProductID)
                .Skip(searchModel.PageSize * searchModel.PageIndex)
                .Take(searchModel.PageSize)
                .Select(product => new ProductListItem
                {
                    ProductID = product.ProductID,
                    ProductName = product.ProductName,
                    ProductPoint = product.ProductPoint,
                    IsAvailable = product.IsAvailable,
                    ImageUrl = product.ImageUrl
                })
                .ToListAsync();

            return result;
        }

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

        public async Task<OperationResult> Update(ProductAddEditModel model)
        {
            var op = new OperationResult("UpdateProduct");
            var product = ToDBModel(model);

            try
            {
                db.Attach(product);
                db.Entry(product).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return op.ToSuccess("Product updated successfully");
            }
            catch (Exception ex)
            {
                return op.ToFailed(("update operation failed") + ex.Message);
            }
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
    }
}
