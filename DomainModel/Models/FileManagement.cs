
using System;
using System.Collections.Generic;

namespace DomainModel.Models;

public class FileManagement
{
    public int FileID { get; set; }

    public int FileTypeID { get; set; }

    public long? ProductID { get; set; }

    public string FilePath { get; set; }

    public string Alt { get; set; }

    public int? SortOrder { get; set; }

    public string UploadingUserID { get; set; }

    public DateTime UploadDate { get; set; }

    public bool IsDefault { get; set; }

    public string ThumbnailFile { get; set; }

    public virtual FileType FileType { get; set; }

    public virtual Product Product { get; set; }
}