using DomainModel.Models;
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
    public interface IFileManagementRepository : IBaseRepositorySearchable<FileManagementAddEditModel, int, FileManagementListItem, FileManagementSearchModel, FileManagementListComplex>
    {
        Task<OperationResult> Add(FileManagementAddEditModel model);
        Task<OperationResult> Delete(int FileID);
        Task<OperationResult> Update(FileManagementAddEditModel model);
        Task<FileManagementAddEditModel> Get(int FileID);
        Task<FileManagement> GetDefaultFileForProduct(int ProductID);
        Task<List<FileManagementListItem>> GetAll();
        Task<FileManagementListComplex> Search(FileManagementSearchModel searchModel);
        Task<OperationResult> RemoveFile(int FileID);
        Task UnsetDefaultFileForProduct(int ProductID);
        Task UpdateDefaultFileForProduct(int ProductID, string newDefaultFilePath);
        Task UpdateDefaultImageForProduct(int ProductID, string defaultImagePath);
        Task UpdateProductDefaultImage(int productID, string defaultImagePath);
    }
}
