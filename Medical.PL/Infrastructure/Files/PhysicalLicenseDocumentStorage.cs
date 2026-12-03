using Medical.BLL.DTOs.Common;
using Medical.BLL.Infrastructure.Files;

namespace Medical.PL.Infrastructure.Files;

public sealed class PhysicalLicenseDocumentStorage(IWebHostEnvironment environment) : ILicenseDocumentStorage
{
    private string UploadDirectory
    {
        get
        {
            string webRootPath = environment.WebRootPath
                ?? Path.Combine(environment.ContentRootPath, "wwwroot");

            return Path.Combine(webRootPath, "uploads");
        }
    }

    public Task<string> WriteFileAsync(UploadedFileDto file)
    {
        return WriteBytesAsync(file.Content, file.FileName);
    }

    public async Task<string> WriteBytesAsync(byte[] data, string originalFileName)
    {
        string extension = Path.GetExtension(originalFileName);
        string fileName = $"{Guid.NewGuid()}{extension}";
        string directory = UploadDirectory;

        Directory.CreateDirectory(directory);
        await File.WriteAllBytesAsync(Path.Combine(directory, fileName), data);

        return fileName;
    }

    public Task DeleteFileAsync(string storedFileName)
    {
        // Database values may contain the public "/uploads/..." path.
        // Only the generated file name is used to resolve a path inside uploads.
        string fileName = Path.GetFileName(storedFileName);

        if (!string.IsNullOrWhiteSpace(fileName))
        {
            string filePath = Path.Combine(UploadDirectory, fileName);
            if (File.Exists(filePath))
                File.Delete(filePath);
        }

        return Task.CompletedTask;
    }
}
