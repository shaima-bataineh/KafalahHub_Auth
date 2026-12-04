using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Service
{
    public interface IPdfService
    {
        byte[] GenerateDonationReceipt(DonationReceiptDto receipt);
    }
}
