using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Reports;

namespace KafalaHub.Core.Service
{
    public interface IPdfService
    {
        byte[] GenerateDonationReceipt(DonationReceiptDto receipt);
        byte[] GenerateDonationsReport(DonationsReportDto report);
    }
}
