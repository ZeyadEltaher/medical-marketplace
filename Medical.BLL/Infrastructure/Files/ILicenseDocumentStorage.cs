using Medical.BLL.DTOs.Common;

namespace Medical.BLL.Infrastructure.Files;

public interface ILicenseDocumentStorage
{
    Task<string> WriteFileAsync(UploadedFileDto file);
    Task<string> WriteBytesAsync(byte[] data, string originalFileName);
    Task DeleteFileAsync(string storedFileName);
}
