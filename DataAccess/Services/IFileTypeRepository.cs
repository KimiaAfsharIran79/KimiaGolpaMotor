using DataAccess.Services;
using DomainModel.ViewModels.FileType;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Services
{
    public interface IFileTypeRepository
    {
        Task<List<FileTypeListItem>> GetAll();
    }
}
