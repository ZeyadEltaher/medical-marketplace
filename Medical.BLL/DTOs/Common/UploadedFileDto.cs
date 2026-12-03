namespace Medical.BLL.DTOs.Common;

/// <summary>
/// Framework-independent representation of an uploaded file.
/// The presentation layer is responsible for reading the HTTP upload.
/// </summary>
public sealed class UploadedFileDto
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public byte[] Content { get; set; } = [];
}
