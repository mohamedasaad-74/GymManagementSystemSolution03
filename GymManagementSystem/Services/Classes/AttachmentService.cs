using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxFileSize = 5 * 1024 * 1024; //5 MB
        private static readonly string[] AllowedExtentions = [".jpg", ".jpeg", ".png"];
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<AttachmentService> _logger;

        public AttachmentService(IWebHostEnvironment env, ILogger<AttachmentService> logger)
        {
            _env = env;
            _logger = logger;
        }
        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

                if (!File.Exists(fullPath)) return false;

                File.Delete(fullPath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete attachment {File}.", fileName);
                return false;
            }
        }

        public (Stream Stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;

            var fullPath = Path.Combine(GetFolderPath(folderName), Path.GetFileName(fileName));

            if (!File.Exists(fullPath)) return null;

            var contentType = Path.GetExtension(fullPath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };

            var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);

            return (stream, contentType);
        }

        public async Task<string?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead) return null;

            if (fileStream.Length == 0) return null;

            if (fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning("Rejected Upload file too large");
                return null;
            }

            var extention = Path.GetExtension(fileName).ToLowerInvariant();

            if (string.IsNullOrEmpty(extention) || !AllowedExtentions.Contains(extention))
            {
                _logger.LogWarning("Rejected Upload , Wrong file extention.");
                return null;
            }

            var UploadsFolder = GetFolderPath(folderName);
            Directory.CreateDirectory(UploadsFolder);

            var StoredFileName =$"{Guid.NewGuid()}{extention}";

            var filePath = Path.Combine(UploadsFolder, StoredFileName);

            try
            {
                await using var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);

                return StoredFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to upload file ");
                return null;
            }

        }
        private string GetFolderPath(string folderName) =>Path.Combine(_env.ContentRootPath, folderName);
    }
}
