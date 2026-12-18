using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Disbursement;

namespace KafalaHub.Core.Service
{
    public interface IDonationService
    {
        Task<PagedResultDto<SponsorDonationHistoryItemDto>> GetMyDonationsAsync(int sponsorId, DonationQueryDto query);
        Task<PagedResultDto<StaffDonationListItemDto>> GetAllDonationsForStaffAsync(StaffDonationQueryDto query);
        Task<PagedResultDto<SponsorshipDonationItemDto>> GetBySponsorshipIdAsync(int sponsorshipId, int currentUserId, string currentUserRole, DonationQueryDto query);
        Task<PdfFileDto> GetDonationReceiptAsync(int donationId, int sponsorId);
        Task CleanUpPendingDonationsAsync();
    }
}
