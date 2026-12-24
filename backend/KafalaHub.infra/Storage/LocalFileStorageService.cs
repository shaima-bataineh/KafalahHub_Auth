using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Storage;

namespace KafalaHub.infra.Storage
{
    public class LocalFileStorageService : IFileStorageService
    {
        private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp", ".pdf"];

        public async Task<string> SaveInvoiceAsync(FileUploadDto file, CancellationToken ct = default)
        {
            if (file is null || file.Length <= 0)
                throw new InvalidFileException("Invoice file is required.");

            // validate file size (max 5MB)
            const long maxFileSize = 5 * 1024 * 1024; // 5 MB

            if (file.Length > maxFileSize)
                throw new InvalidFileException("Invoice file size cannot exceed 5 MB.");

            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
                throw new InvalidFileException("Invalid invoice file format. Only images and PDF files are allowed.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "invoices");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadsFolder, uniqueFileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.Content.CopyToAsync(stream, ct);

            return $"/uploads/invoices/{uniqueFileName}";
        }

        public async Task<string> SaveBeneficiaryPhotoAsync(FileUploadDto file, CancellationToken ct = default)

        {
            if (file is null || file.Length <= 0)
                throw new InvalidFileException("Beneficiary photo is required.");

            const long maxFileSize = 5 * 1024 * 1024; // 5 MB

            if (file.Length > maxFileSize)
                throw new InvalidFileException("Photo size cannot exceed 5 MB.");

            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();

            string[] allowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

            if (string.IsNullOrWhiteSpace(ext) || !allowedExtensions.Contains(ext))
                throw new InvalidFileException("Invalid photo format. Only JPG, JPEG, PNG and WEBP are allowed.");

            var uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "uploads",
                "beneficiaries"
            );

            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadsFolder, uniqueFileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.Content.CopyToAsync(stream, ct);

            return $"/uploads/beneficiaries/{uniqueFileName}";
        }


        public async Task<string> SaveCategoryImageAsync(FileUploadDto file, CancellationToken ct = default)
        {
            if (file is null || file.Length <= 0)
                throw new InvalidFileException("Category image is required.");

            const long maxFileSize = 5 * 1024 * 1024; // 5 MB

            if (file.Length > maxFileSize)
                throw new InvalidFileException("Image size cannot exceed 5 MB.");

            var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();

            string[] allowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];

            if (string.IsNullOrWhiteSpace(ext) || !allowedExtensions.Contains(ext))
                throw new InvalidFileException("Invalid image format. Only JPG, JPEG, PNG and WEBP are allowed.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "categories");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadsFolder, uniqueFileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.Content.CopyToAsync(stream, ct);

            return $"/uploads/categories/{uniqueFileName}";
        }

        public void DeleteFile(string? relativeUrl)
        {
            // only files inside the categories folder can be deleted
            if (string.IsNullOrWhiteSpace(relativeUrl) ||
                !relativeUrl.StartsWith("/uploads/categories/") || relativeUrl.Contains(".."))
                return;

            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativeUrl.TrimStart('/'));

            if (File.Exists(path))
                File.Delete(path);
        }

    }
}
