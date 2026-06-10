using DomainModel.Models;
using Framework.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.FileProviders;
using System.Security.Policy;

namespace GolpaMotor.Services
{
     public class FileManager:IFileManager,IHostEnvironment
    {
        private readonly IHostEnvironment env;

        public string ApplicationName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public IFileProvider ContentRootFileProvider { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string ContentRootPath { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string EnvironmentName { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public FileManager(IHostEnvironment env)
            {
                this.env = env;
            }

            public bool RemoveFile(string path)
            {
                if (path == null || path.ToLower() == "~/pics/noimage.jpg" || path.ToLower() == "~/pics/nofile.png")
                {
                    Console.WriteLine("Path is invalid or default image.");
                    return false;
                }

                string url = env.ContentRootPath + @"\wwwroot" + path.Substring(1).Replace(@"/", @"\");
                Console.WriteLine($"Calculated file path: {url}");

                if (!System.IO.File.Exists(url))
                {
                    Console.WriteLine("File does not exist.");
                    return false;
                }

                try
                {
                    System.IO.File.Delete(url);
                    Console.WriteLine("File deleted successfully.");
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting file: {ex.Message}");
                    return false;
                }
            }

            public OperationResult SaveFile(IFormFile file, string FolderName, long MinCapacity, long MaxCapacity)
            {
                OperationResult op = new OperationResult("SaveFile");
                if (!ValidateFileName(file).Success)
                {
                    return op.ToFailed(op.Message);
                }
                if (!ValidateFileSize(file, MinCapacity, MaxCapacity).Success)
                {
                    return op.ToFailed(op.Message);
                }
                var fileName = Path.GetFileName(file.FileName);
                string uniqeFileName = ToUniqueFileName(fileName);
                string relativeAddress = ToRelativeAddress(FolderName, uniqeFileName);
                string physicalAddress = ToPhysicalAddress(uniqeFileName, FolderName);
                FileStream fs = new FileStream(physicalAddress, FileMode.Create);
                try
                {
                    file.CopyTo(fs);
                    return op.ToSuccess(relativeAddress);
                }
                catch (Exception ex)
                {
                    return op.ToFailed(ex.Message);
                }
                finally
                {
                    fs.Close();
                    fs.Dispose();
                }
            }

            public string ToPhysicalAddress(string FileName, string FolderName)
            {
                return env.ContentRootPath + @"\wwwroot\" + FolderName + @"\" + FileName;
            }

            public string ToRelativeAddress(string Folder, string UniqueFileName)
            {
                return @"~/" + Folder + @"/" + UniqueFileName;
            }

            public string ToUniqueFileName(string FileName)
            {
                return Guid.NewGuid().ToString().Replace("-", "_") + FileName;

            }

            public OperationResult ValidateFileName(IFormFile file)
            {
                OperationResult op = new OperationResult("ValidateFileName");
                if (file.FileName == null)
                {
                    return op.ToFailed("نام فایل غیر مجاز است");
                }
                List<string> IISExteubleExtension = new List<string>
            {
                ".php",".asp",".asa",".ascx",".asax",".master",".skin",".browser",".sitemap",".config",".cs",".csproj",".vb",".vbproj",".webinfo",".licx",".resx",".pl",
                ".resources",".mdb",".vjsproj",".java",".jsl",".ldb",".dsdgm",".ssdgm",".lsad",".ssmap",".cd",".dsprototype",".lsaprototype",".msgx",".vsdisco",".exe",
                ".sdm",".sdmDocument",".mdf",".ldf",".ad",".dd",".ldd",".sd",".lddprototype",".adprototype",".exclude",".refresh",".compiled",".cgi",".asmx",".aspx",".py",".dll"
            };
                if (file.FileName == null)
                {
                    return op.ToFailed("نام فایل غیر مجاز است");
                }
                string FileName = file.FileName;
                FileName = FileName.Trim().ToLower();
                foreach (string item in IISExteubleExtension)
                {
                    if (FileName.Contains(item))
                    {
                        return op.ToFailed("نام فایل غیر مجاز است");
                    }
                }
                return op.ToSuccess("نام فایل  مجاز است");
            }

            public OperationResult ValidateFileSize(IFormFile file, long MinCapacity, long MaxCapacity)
            {
                OperationResult op = new OperationResult("ValidateFileSize");
                if (file.Length < MinCapacity || file.Length > MaxCapacity)
                {
                    return op.ToFailed("حجم فایل غیر مجاز است");
                }
                else
                {
                    return op.ToSuccess("حجم فایل مجاز است");
                }
            }

            public List<string> GetValidFileExtensions(int FileType)
            {
                List<string> validExtensions = new List<string>();

                switch (FileType)
                {
                    case 1: // تصویر
                        validExtensions.AddRange(new[] { ".jpg", ".jpeg", ".png", ".gif" });
                        break;
                    case 2: // صوتی
                        validExtensions.AddRange(new[] { ".mp3", ".wav", ".ogg", ".flac", ".aac", ".m4a" });
                        break;
                    case 3: // پی دی اف
                        validExtensions.Add(".pdf");
                        break;
                    case 4: // فیلم
                        validExtensions.AddRange(new[] { ".mp4", ".avi", ".mov", ".mkv" });
                        break;
                    default:
                        break;
                }

                return validExtensions;
            }

        }

   
}
