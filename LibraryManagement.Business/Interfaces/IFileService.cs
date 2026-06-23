using Microsoft.AspNetCore.Http;

namespace LibraryManagement.Business.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveFileAsync(IFormFile file, string folder);
        void DeleteFile(string? filePath);
    }
}
