using FluentValidation;
using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;

namespace KafalaHub.infra.Service
{
    public class DonationService(IDonationRepository donationRepository, IValidator<DonationQueryDto> donationQueryValidator, IValidator<StaffDonationQueryDto> staffDonationQueryValidator) : IDonationService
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

            var sponsorship = await donationRepository.GetSponsorshipByIdAsync(sponsorshipId)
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
    }
}
