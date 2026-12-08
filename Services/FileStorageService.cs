namespace Inti.Services;

public class FileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _config;
    private readonly string[] _allowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB

    public FileStorageService(IWebHostEnvironment env, IConfiguration config)
    {
        _env = env;
        _config = config;
    }

    public async Task<string?> SaveFileAsync(IFormFile? file, string subFolder)
    {
        if (file == null || file.Length == 0) return null;

        if (file.Length > MaxFileSize)
        {
            throw new InvalidOperationException("Ukuran file tidak boleh melebihi 5MB.");
        }

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_allowedExtensions.Contains(ext))
        {
            throw new InvalidOperationException("Format file tidak didukung. Gunakan JPG, PNG, atau WEBP.");
        }

        var fileName = $"{Guid.NewGuid():N}{ext}";
        var uploadBase = Path.Combine(_env.WebRootPath, "uploads", subFolder);

        if (!Directory.Exists(uploadBase))
        {
            Directory.CreateDirectory(uploadBase);
        }

        var filePath = Path.Combine(uploadBase, fileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/uploads/{subFolder}/{fileName}";
    }

    public void DeleteFile(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return;

        var fullPath = Path.Combine(_env.WebRootPath, relativePath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(fullPath))
        {
            try
            {
                File.Delete(fullPath);
            }
            catch
            {
                // Ignore delete errors
            }
        }
    }
}

