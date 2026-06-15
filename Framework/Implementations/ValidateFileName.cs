using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Framework.Implementations
{
    public static class ValidateFileName
    {
        public static bool CheckFileName(this string FileName)
        {
            if (FileName==null)
            {
                return false;
            }
            FileName = FileName.Trim().ToLower();
            if (FileName.Contains(".php")|| FileName.Contains(".asp") || FileName.Contains(".ascx"))
            {
                return false ;
            }
            return true;
        }
        public static string ToUniqueFileName(this string FileName)
        {
           return Guid.NewGuid().ToString().Replace("-","_")+FileName;
        }
    }
}
//نسخه بهینه chatgpt
//    public static class ValidateFileName
//    {
//    // لیست کامل پسوندهای اجرایی و خطرناک
//    private static readonly string[] BlockedExtensions = {
//    // ASP.NET / IIS controlled
//    ".asax", ".ascx", ".ashx", ".asmx", ".aspx", ".cd", ".compile",
//    ".master", ".browser", ".config", ".cs", ".csproj", ".vb", ".vbproj",
//    ".webinfo", ".disco", ".vsdisco", ".dsdgm", ".dsprototype", ".mdb",
//    ".java", ".jsl", ".ldb", ".mdf", ".ldf", ".ad", ".dd", ".ldd",
//    ".sd", ".sdm", ".adprototype", ".lddprototype", ".exclude",
//    ".refresh", ".compiled", ".msgx",

//    // Classic IIS / CGI
//    ".asp", ".ida", ".idc", ".shtm", ".shtml", ".stm",

//    // Windows executables (PE)
//    ".exe", ".dll", ".sys", ".acm", ".ax", ".cpl", ".drv", ".efi",
//    ".mui", ".ocx", ".scr", ".tsp", ".mun", ".msstyles",

//    // PE common
//    ".pif", ".com"
//      };
//    public static bool CheckFileName(this string fileName)
//        {
//            if (string.IsNullOrWhiteSpace(fileName))
//                return false;

//            fileName = fileName.Trim().ToLower();

//            string extension = Path.GetExtension(fileName);
//            if (string.IsNullOrEmpty(extension))
//                return false;

//            return !Array.Exists(BlockedExtensions, ext => ext == extension);
//        }

//      public static string ToUniqueFileName(this string fileName)
//      {
//          if (string.IsNullOrWhiteSpace(fileName))
//              throw new ArgumentException("File name cannot be null or empty.", nameof(fileName));

//          string extension = Path.GetExtension(fileName);
//          string uniqueName = Guid.NewGuid().ToString("N") + extension; // N یعنی بدون خط تیره

//          return uniqueName;
//      }
//    }
//چک کردن هدر فایل برای تصویر
//public static class ImageValidator
//{
//    public static bool IsImageFile(string filePath)
//    {
//        byte[] buffer = new byte[8];
//        using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
//        {
//            if (fs.Length < buffer.Length)
//                return false;

//            fs.Read(buffer, 0, buffer.Length);
//        }

//        // بررسی JPEG
//        if (buffer[0] == 0xFF && buffer[1] == 0xD8 && buffer[2] == 0xFF)
//            return true;

//        // بررسی PNG
//        byte[] pngHeader = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
//        if (buffer.AsSpan(0, 8).SequenceEqual(pngHeader))
//            return true;

//        // بررسی GIF
//        byte[] gif87a = new byte[] { 0x47, 0x49, 0x46, 0x38, 0x37, 0x61 };
//        byte[] gif89a = new byte[] { 0x47, 0x49, 0x46, 0x38, 0x39, 0x61 };
//        if (buffer.AsSpan(0, 6).SequenceEqual(gif87a) || buffer.AsSpan(0, 6).SequenceEqual(gif89a))
//            return true;

//        // بررسی BMP
//        if (buffer[0] == 0x42 && buffer[1] == 0x4D)
//            return true;

//        // بررسی TIFF
//        if ((buffer[0] == 0x49 && buffer[1] == 0x49 && buffer[2] == 0x2A && buffer[3] == 0x00) ||
//            (buffer[0] == 0x4D && buffer[1] == 0x4D && buffer[2] == 0x00 && buffer[3] == 0x2A))
//            return true;

//        return false;
//    }
//نحوه استفاده:
//bool isValid = ImageValidator.IsImageFile(@"C:\path\to\your\file.jpg");

//روش 2
//public static bool CheckFileName(this string FileName)
//{
//    if (string.IsNullOrWhiteSpace(FileName))
//        return false;

//    FileName = FileName.Trim().ToLower();

//    // پسوندهای غیرمجاز خطرناک
//    string[] blockedExtensions = { ".php", ".asp", ".ascx", ".aspx", ".exe", ".bat" };
//    if (blockedExtensions.Any(ext => FileName.EndsWith(ext)))
//        return false;

//    // فقط پسوندهای مجاز
//    string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
//    if (!allowedExtensions.Any(ext => FileName.EndsWith(ext)))
//        return false;

//    return true;
//}

