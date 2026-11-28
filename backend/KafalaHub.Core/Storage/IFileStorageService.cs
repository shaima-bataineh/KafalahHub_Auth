using KafalaHub.Core.DTOs.Disbursement;

namespace KafalaHub.Core.Storage
{
    public interface IFileStorageService
    {
        Task<string> SaveInvoiceAsync(FileUploadDto file, CancellationToken ct = default);
    }



}
