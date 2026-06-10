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
    public interface IProductRepository : IBaseRepositorySearchable<ProductAddEditModel, long, ProductListItem, ProductSearchModel, ProductListComplex>
    {
        Task<OperationResult> Add(ProductAddEditModel model); 
        Task<ProductAddEditModel> Get(long ProductID); 
        Task<string> GetProductNameById(long? ProductID);
        Task<List<ProductListItem>> GetAllProducts();
        Task<List<FileManagementListItem>> GetProductFiles(long ProductID);
        Task<OperationResult> Update(ProductAddEditModel model);
        Task<OperationResult> UpdateFilePath(int fileId, string newPath);
        Task<OperationResult> Delete(long ProductID);
        Task<OperationResult> DeleteFilesByProductID(long ProductID);
        Task<OperationResult> RemoveProductDefaultFile(long ProductID);
        Task<bool> IsProductDeleted(long productID);
        Task<ProductListComplex> Search(ProductSearchModel searchModel);
        Task<List<ProductListItem>> SearchProducts(ProductSearchModel searchModel);


    }
}
