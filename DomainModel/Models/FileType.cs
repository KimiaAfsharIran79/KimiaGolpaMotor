
using System;
using System.Collections.Generic;

namespace DomainModel.Models;

public class FileType
{
    public int FileTypeID { get; set; }

    public string FileTypeName { get; set; }

    public string FileTypeExtensions { get; set; }

    public string Description { get; set; }

    public virtual ICollection<FileManagement> FileManagements { get; set; } = new List<FileManagement>();
}