namespace ThienRPGNews.Services.FileStorage
{
    // [FILE-STORAGE]
    public interface IFileStorageService
    {
        Task<(string Url, string PublicId)> UploadFileAsync(IFormFile file, string folderName = "uploads", UploadType type = UploadType.General);
        Task<bool> DeleteFileAsync(string publicId);
    }
}
