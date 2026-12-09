using Microsoft.AspNetCore.Http;

namespace PalidArt.Admin.BL.Services.Abstracts.External;

public interface IFileService
{
    Task<string> SaveImageAsync(IFormFile file, string folderPath);
    Task DeleteImageAsync(string file);
}
