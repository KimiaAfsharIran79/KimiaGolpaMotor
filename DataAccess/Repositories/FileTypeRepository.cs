using DataAccess.Services;
using DomainModel.Models;
using DomainModel.ViewModels.FileType;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repositories
{
    public class FileTypeRepository : IFileTypeRepository
    {
        private readonly GolpaMotorDbContext db;
        public FileTypeRepository(GolpaMotorDbContext db)
        {
            this.db = db;
        }

        public async Task<List<FileTypeListItem>> GetAll()
        {
            return await db.FileTypes
                .AsNoTracking() 
                .Select(x => new FileTypeListItem
                {
                    FileTypeExtensions = x.FileTypeExtensions,
                    FileTypeID = x.FileTypeID,
                    FileTypeName = x.FileTypeName,
                })
                .ToListAsync();
        }
    }
}
