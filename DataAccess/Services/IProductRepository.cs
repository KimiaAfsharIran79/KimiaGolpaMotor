using DomainModel.ViewModels.Product;
using DomainModel.ViewModels.FileManagement;
using Framework.Common;
using Framework.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Services
{
    public interface IProductRepository 
    {
        Task<OperationResult> Add(ProductAddEditModel product);
        Task<OperationResult> Update(ProductAddEditModel product);
        Task<OperationResult> Delete(long productID);
        Task<ProductAddEditModel?> Get(long productID);
        Task<List<ProductListItem>> GetAll();
        Task<ProductDetailsModel?> GetDetails(long productID);
        Task<bool> Exists(long productID);
        Task<ProductListComplexModel> Search(ProductSearchModel sm);
        Task RemoveImage(long productID);

        //آراد
        Task<string> GetProductNameById(long? ProductID);
        Task<List<FileManagementListItem>> GetProductFiles(long ProductID);
        Task<List<ProductListItem>> GetAllProducts();
        Task<OperationResult> UpdateFilePath(int fileId, string newPath);
        Task<OperationResult> DeleteFilesByProductID(long ProductID);
        Task<OperationResult> RemoveProductDefaultFile(long ProductID);
        Task<bool> IsProductDeleted(long productID);
        //Task<ProductListComplex> Search(ProductSearchModel searchModel);
        Task<List<ProductListItem>> SearchProducts(ProductSearchModel searchModel);
    }
}
