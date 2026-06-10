using Framework.Common;

namespace GolpaMotor.Services
{
    public interface IFileManager
    {
        bool RemoveFile(string path);
        string ToPhysicalAddress(string FileName, string FolderName);
        OperationResult SaveFile(IFormFile file, string FolderName, long MinCapacity, long MaxCapacity);
        OperationResult ValidateFileSize(IFormFile file, long MinCapacity, long MaxCapacity);
        OperationResult ValidateFileName(IFormFile file);
        string ToUniqueFileName(string FileName);
        string ToRelativeAddress(string UniqueFileName, string Folder);
        List<string> GetValidFileExtensions(int FileType);
    }
}
