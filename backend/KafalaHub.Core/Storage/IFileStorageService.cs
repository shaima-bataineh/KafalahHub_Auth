using KafalaHub.Core.DTOs.Disbursement;

namespace KafalaHub.Core.Storage
{
    public interface IFileStorageService
    {
        Task<string> SaveInvoiceAsync(FileUploadDto file, CancellationToken ct = default);
        Task<string> SaveBeneficiaryPhotoAsync(FileUploadDto file, CancellationToken ct = default);

        // use same fileuploaddto for saving beneficiary photo, but you can create a new dto if you want to separate the two
        Task<string> SaveCategoryImageAsync(FileUploadDto file, CancellationToken ct = default);
        void DeleteFile(string? relativeUrl);
    }



}
