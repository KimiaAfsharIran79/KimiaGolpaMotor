using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.ViewModels.FileManagement
{
    public class FileManagementListItem
    {
        public int FileID { get; set; }
        public string FileTypeName{ get; set; }
        public string? ProductName { get; set; }
        public string? BlogName { get; set; }
        public string FilePath { get; set; }
        public string ThumbnailPath { get; set; }
        public bool IsDefault { get; set; }
        public int FileTypeID { get; set; }
    }
}
