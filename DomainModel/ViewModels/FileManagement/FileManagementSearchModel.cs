using Framework.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainModel.ViewModels.FileManagement
{
    public class FileManagementSearchModel : PageModel
    {
        public int? FileID { get; set; }
        public int? FileTypeID { get; set; }
        public long? ProductID { get; set; }
        public string? ProductName { get; set; }
        public bool? IsDefault { get; set; }
    }
}
