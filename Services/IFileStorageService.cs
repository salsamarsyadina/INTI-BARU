namespace Inti.Services;

public interface IFileStorageService
{
    Task<string?> SaveFileAsync(IFormFile? file, string subFolder);
    void DeleteFile(string? relativePath);
}

