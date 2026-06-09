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
        public int? BlogID { get; set; }
        public string? BlogName{ get; set; }
        public string? ProductName { get; set; }
        //public string? FromRegDate { get; set; }
        //public string? ToRegDate { get; set; }
        public bool? IsDefault { get; set; }
    }
}
