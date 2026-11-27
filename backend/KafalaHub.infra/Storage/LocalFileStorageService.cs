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
    }
}
