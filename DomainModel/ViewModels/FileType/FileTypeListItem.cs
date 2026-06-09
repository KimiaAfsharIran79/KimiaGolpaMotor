using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.ViewModels.FileType
{
    public class FileTypeListItem
    {
        public int FileTypeID { get; set; }
        public string FileTypeName { get; set; }
        public string FileTypeExtensions { get; set; }
    }
}
