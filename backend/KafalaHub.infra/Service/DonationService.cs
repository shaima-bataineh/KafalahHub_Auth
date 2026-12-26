using FluentValidation;
using Hangfire;
using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;

namespace KafalaHub.infra.Service
{
    public class DonationService(
        IDonationRepository donationRepository,
        ISponsorshipRepository sponsorshipRepository,
        IValidator<DonationQueryDto> donationQueryValidator,
        IValidator<StaffDonationQueryDto> staffDonationQueryValidator,
        IPdfService pdfService,
        INotificationService notificationService) : IDonationService
    {
        private const int MaxPageSize = 50;
        public async Task<PagedResultDto<SponsorDonationHistoryItemDto>> GetMyDonationsAsync(int sponsorId, DonationQueryDto query)
        {
            if (sponsorId <= 0)
                throw new ArgumentException("SponsorId must be greater than zero.");
            await donationQueryValidator.ValidateAndThrowAsync(query);

            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, MaxPageSize);

            var (items, totalCount) = await donationRepository.GetPagedBySponsorAsync(sponsorId, query.Status, pageNumber, pageSize);

            var totalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)pageSize);

            var mappedItems = items.Select(d => d.ToHistoryItemDto()).ToList();

            return new PagedResultDto<SponsorDonationHistoryItemDto>(
                Items: mappedItems,
                PageNumber: pageNumber,
                PageSize: pageSize,
                TotalCount: totalCount,
                TotalPages: totalPages,
                HasPreviousPage: pageNumber > 1,
                HasNextPage: pageNumber < totalPages
            );



        }


        public async Task<PagedResultDto<StaffDonationListItemDto>> GetAllDonationsForStaffAsync(StaffDonationQueryDto query)
        {

            await staffDonationQueryValidator.ValidateAndThrowAsync(query);


            DateTime? fromDateUtc = query.FromDate.HasValue
                ? DateTime.SpecifyKind(query.FromDate.Value.Date, DateTimeKind.Utc)
                : null;

            DateTime? toDateExclusiveUtc = query.ToDate.HasValue
                ? DateTime.SpecifyKind(query.ToDate.Value.Date.AddDays(1), DateTimeKind.Utc)
                : null;

            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, MaxPageSize);

            var (items, totalCount) = await donationRepository.GetPagedForStaffAsync(
                query.Status,
                fromDateUtc,
                toDateExclusiveUtc,
                query.NeedCategoryId,
                query.SponsorId,
                pageNumber,
                pageSize
                );

            var totalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)pageSize);

            var mappedItems = items.Select(d => d.ToStaffListItemDto()).ToList();

            return new PagedResultDto<StaffDonationListItemDto>(
                Items: mappedItems,
                PageNumber: pageNumber,
                PageSize: pageSize,
                TotalCount: totalCount,
                TotalPages: totalPages,
                HasPreviousPage: pageNumber > 1,
                HasNextPage: pageNumber < totalPages
            );
        }
        public async Task<PagedResultDto<SponsorshipDonationItemDto>> GetBySponsorshipIdAsync(int sponsorshipId, int currentUserId, string currentUserRole, DonationQueryDto query)
        {
            if (sponsorshipId <= 0)
                throw new ArgumentException("SponsorshipId must be greater than zero.");

            if (currentUserId <= 0)
                throw new ArgumentException("CurrentUserId must be greater than zero.");

            await donationQueryValidator.ValidateAndThrowAsync(query);

            var sponsorship = await sponsorshipRepository.GetByIdAsync(sponsorshipId)
                ?? throw new NotFoundException($"Sponsorship {sponsorshipId} was not found.");

            var isStaff = string.Equals(currentUserRole, "Admin", StringComparison.OrdinalIgnoreCase)
                       || string.Equals(currentUserRole, "CaseOfficer", StringComparison.OrdinalIgnoreCase);

            var isOwningSponsor = string.Equals(currentUserRole, "Sponsor", StringComparison.OrdinalIgnoreCase)
                               && sponsorship.SponsorId == currentUserId;

            if (!isStaff && !isOwningSponsor)
                throw new ForbiddenException("You can only view payment history for your own sponsorships.");

            var pageNumber = query.PageNumber < 1 ? 1 : query.PageNumber;
            var pageSize = query.PageSize < 1 ? 10 : Math.Min(query.PageSize, MaxPageSize);

            var (items, totalCount) = await donationRepository.GetPagedBySponsorshipAsync(sponsorshipId, query.Status, pageNumber, pageSize);

            var totalPages = totalCount == 0
                ? 0
                : (int)Math.Ceiling(totalCount / (double)pageSize);

            var mappedItems = items.Select(d => d.ToSponsorshipDonationItemDto()).ToList();

            return new PagedResultDto<SponsorshipDonationItemDto>(
                Items: mappedItems,
                PageNumber: pageNumber,
                PageSize: pageSize,
                TotalCount: totalCount,
                TotalPages: totalPages,
                HasPreviousPage: pageNumber > 1,
                HasNextPage: pageNumber < totalPages
            );
        }

        //public Task<Donation?> GetByIdWithDetailsAsync(int id)
        //{
        //    throw new NotImplementedException();
        //}


        public async Task<PdfFileDto> GetDonationReceiptAsync(int donationId, int sponsorId)
        {

            if (donationId <= 0)
                throw new ArgumentException("DonationId must be greater than zero.");

            if (sponsorId <= 0)
                throw new ArgumentException("SponsorId must be greater than zero.");

            var donation = await donationRepository.GetByIdWithDetailsAsync(donationId)
                ?? throw new NotFoundException($"Donation {donationId} was not found.");

            if (donation.SponsorId != sponsorId)
                throw new ForbiddenException("You can only download receipts for your own donations.");

            if (donation.Status != DonationStatus.Paid)
                throw new ArgumentException("A receipt can only be downloaded for a paid donation.");

            var receiptDto = donation.ToReceiptDto();
            var pdfBytes = pdfService.GenerateDonationReceipt(receiptDto);
            var fileName = $"KafalaHub-Receipt-{receiptDto.ReceiptNumber}.pdf";

            return new PdfFileDto(pdfBytes, fileName);
        }
        public async Task CleanUpPendingDonationsAsync()
        {
            var expirationDate = DateTime.UtcNow.AddHours(-24);

            var donations = await donationRepository
                .GetExpiredPendingDonationsAsync(expirationDate);

            foreach (var donation in donations)
            {
                donation.Status = DonationStatus.Failed;
            }

            await donationRepository.SaveChangesAsync();

            foreach (var donation in donations)
            {
                await notificationService.CreateNotificationAsync(new Notification
                {
                    UserId = donation.SponsorId,
                    Title = "Donation Failed",
                    Message = "Your donation has expired because the payment was not completed within 24 hours.",
                    IsRead = false
                });

                var emailBody = $@"
            <h2>Donation Failed</h2>
            <p>Hello {donation.Sponsor.FullName},</p>
            <p>Your donation of {donation.Amount} was not completed within 24 hours.</p>
            <p>Your donation has been marked as failed.</p>
            <p>Thank you for supporting our mission.</p>";

                BackgroundJob.Schedule<IEmailService>(
                    service => service.SendEmailAsync(
                        donation.Sponsor.Email,
                        "Donation Failed",
                        emailBody
                    ),
                    TimeSpan.FromSeconds(donations.IndexOf(donation) * 11)
                );
            }
        }
    }
}
