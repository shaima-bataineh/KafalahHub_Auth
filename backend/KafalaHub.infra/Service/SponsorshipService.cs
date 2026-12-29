using FluentValidation;
using Hangfire;
using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.DTOs.Sponsorship;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using KafalaHub.infra.Data;
using KafalaHub.infra.Repository;
using Microsoft.Extensions.Logging;
using KafalaHub.Core.Constants;

namespace KafalaHub.infra.Service;

public class SponsorshipService(ISponsorshipRepository sponsorshipRepository, IValidator<CreateSponsorshipRequestDto> createValidator, INotificationService notificationService, IEmailService emailService,
    ILogger<SponsorshipService> logger, IUnitOfWork unitOfWork, IAuditService auditService) : ISponsorshipService
{

    public async Task CreateSponsorshipRequestAsync(int sponsorId, CreateSponsorshipRequestDto request)
    {
        await createValidator.ValidateAndThrowAsync(request);

        var sponsorExists = await sponsorshipRepository.SponsorExistsAsync(sponsorId);

        if (!sponsorExists)
            throw new NotFoundException("Sponsor not found.");

        var beneficiary = await sponsorshipRepository.GetBeneficiaryByIdAsync(request.BeneficiaryId)
            ?? throw new NotFoundException("Beneficiary not found.");

        if (beneficiary.Status != BeneficiaryStatus.Waiting)
            throw new ConflictException("Beneficiary is not available for sponsorship.");

        if (request.MonthlyAmount < beneficiary.MonthlyNeed)
            throw new ValidationException("Monthly amount must be equal to or greater than the beneficiary's monthly need.");

        // Check if the sponsor already has a pending request for this beneficiary.
        // If a pending request exists, only allow updating it when the new amount is higher.
        var existingRequest = await sponsorshipRepository.GetPendingRequestAsync(sponsorId, request.BeneficiaryId);

        if (existingRequest != null)
        {
            if (request.MonthlyAmount <= existingRequest.MonthlyAmount)
                throw new ConflictException("You already have a pending request with an equal or higher amount.");

            existingRequest.MonthlyAmount = request.MonthlyAmount;

            await sponsorshipRepository.SaveChangesAsync();

            return;
        }


        var sponsorship = request.ToEntity(sponsorId);

        await sponsorshipRepository.AddAsync(sponsorship);
        await sponsorshipRepository.SaveChangesAsync();

        var createdSponsorship = await sponsorshipRepository.GetSponsorshipRequestByIdAsync(sponsorship.Id);

        var caseOfficers = await sponsorshipRepository.GetCaseOfficersAsync();

        foreach (var officer in caseOfficers)
        {
            // Create In-App Notification
            await notificationService.CreateNotificationAsync(new Notification
            {
                UserId = officer.Id,
                Title = "New Sponsorship Request",
                Message = $"{createdSponsorship!.Sponsor.FullName} requested to sponsor {createdSponsorship.Beneficiary.FullName}.",
                Link = "/sponsorships",
                IsRead = false
            });

            // Send Email in Background using Hangfire
            var emailBody = $@"
        <h2>New Sponsorship Request</h2>
        <p>Hello {officer.FullName},</p>
        <p>{createdSponsorship.Sponsor.FullName} has submitted a sponsorship request for {createdSponsorship.Beneficiary.FullName}.</p>
        <p>Monthly Amount: {createdSponsorship.MonthlyAmount}</p>
        <p>Please review the request.</p>";

            BackgroundJob.Schedule<IEmailService>(
                service => service.SendEmailAsync(
                    officer.Email,
                    "New Sponsorship Request",
                    emailBody),
                TimeSpan.FromSeconds(caseOfficers.IndexOf(officer) * 11)
            );
        }
    }

    public async Task ApproveSponsorshipRequestAsync(int sponsorshipId)
    {
        var sponsorship = await sponsorshipRepository
            .GetSponsorshipRequestByIdAsync(sponsorshipId)
            ?? throw new NotFoundException("Sponsorship request not found.");

        if (sponsorship.Status != SponsorshipStatus.Requested)
            throw new ConflictException("Only requested sponsorships can be approved.");

        var otherRequests = new List<Sponsorship>();

        await unitOfWork.ExecuteInTransactionAsync(async () =>
        {
            // Lock Beneficiary Row
            var beneficiary = await sponsorshipRepository
                .GetBeneficiaryForUpdateAsync(sponsorship.BeneficiaryId)
                ?? throw new NotFoundException("Beneficiary not found.");

            // Check Active Sponsorship after acquiring the lock
            var hasActiveSponsorship = await sponsorshipRepository
                .HasActiveSponsorshipAsync(sponsorship.BeneficiaryId);

            if (hasActiveSponsorship)
                throw new ConflictException(
                    "Beneficiary already has an active sponsorship.");

            // Get other pending requests
            otherRequests = await sponsorshipRepository
                .GetPendingRequestsByBeneficiaryIdAsync(
                    sponsorship.BeneficiaryId,
                    sponsorship.Id);

            var decisionDate = DateTime.UtcNow;

            // Approve selected request
            sponsorship.Status = SponsorshipStatus.Active;
            sponsorship.DecisionAt = decisionDate;
            sponsorship.StartDate = decisionDate;
            sponsorship.NextDueDate = decisionDate;

            beneficiary.Status = BeneficiaryStatus.Sponsored;

            // Reject other pending requests
            foreach (var request in otherRequests)
            {
                request.Status = SponsorshipStatus.Rejected;
                request.DecisionAt = decisionDate;
            }

            await sponsorshipRepository.SaveChangesAsync();
        });

        await auditService.LogAsync(AuditActions.SponsorshipApproved, AuditEntities.Sponsorship, sponsorship.Id,
            $"Approved the request of {sponsorship.Sponsor.FullName} for beneficiary {sponsorship.BeneficiaryId}.");

        foreach (var autoRejected in otherRequests)
            await auditService.LogAsync(AuditActions.SponsorshipRejected, AuditEntities.Sponsorship, autoRejected.Id,
                "Rejected automatically because another request was approved.");

        // Notify rejected sponsors
        foreach (var request in otherRequests)
        {
            await notificationService.CreateNotificationAsync(new Notification
            {
                UserId = request.SponsorId,
                Title = "Sponsorship Request Rejected",
                Message = "Your sponsorship request has been rejected because another sponsor's request for this beneficiary was approved.",
                IsRead = false
            });

            var rejectionEmailBody = $@"
        <h2>Sponsorship Request Rejected</h2>
        <p>Hello {request.Sponsor.FullName},</p>
        <p>Your sponsorship request has been rejected because another sponsor's request for this beneficiary was approved.</p>
        <p>Thank you for your interest in supporting our mission.</p>";

            BackgroundJob.Schedule<IEmailService>(
                service => service.SendEmailAsync(
                    request.Sponsor.Email,
                    "Sponsorship Request Rejected",
                    rejectionEmailBody),
                TimeSpan.FromSeconds(otherRequests.IndexOf(request) * 11 + 11)
            );
        }

        // Notify approved sponsor
        await notificationService.CreateNotificationAsync(new Notification
        {
            UserId = sponsorship.SponsorId,
            Title = "Sponsorship Approved",
            Message = "Your sponsorship request has been approved.",
            IsRead = false
        });

        // Send approval email
        var emailBody = $@"
    <h2>Sponsorship Approved</h2>
    <p>Hello {sponsorship.Sponsor.FullName},</p>
    <p>Your sponsorship request has been approved successfully.</p>
    <p>Thank you for supporting our mission.</p>";

        BackgroundJob.Schedule<IEmailService>(
            service => service.SendEmailAsync(
                sponsorship.Sponsor.Email,
                "Sponsorship Approved",
                emailBody),
            TimeSpan.FromSeconds(otherRequests.Count * 11 + 11)
        );
    }
    public async Task RejectSponsorshipRequestAsync(int sponsorshipId, string? reason)
    {
        var sponsorship = await sponsorshipRepository.GetSponsorshipRequestByIdAsync(sponsorshipId)
            ?? throw new NotFoundException("Sponsorship request not found.");

        if (sponsorship.Status != SponsorshipStatus.Requested)
            throw new ConflictException("Only requested sponsorships can be rejected.");

        sponsorship.Status = SponsorshipStatus.Rejected;
        sponsorship.DecisionAt = DateTime.UtcNow;
        sponsorship.DecisionReason = reason;

        await sponsorshipRepository.SaveChangesAsync();

        await notificationService.CreateNotificationAsync(new Notification
        {
            UserId = sponsorship.SponsorId,
            Title = "Sponsorship Rejected",
            Message = string.IsNullOrWhiteSpace(reason)
                ? "Your sponsorship request has been rejected."
                : $"Your sponsorship request has been rejected. Reason: {reason}",
            IsRead = false
        });

        var emailBody = $@"
        <h2>Sponsorship Rejected</h2>
        <p>Hello {sponsorship.Sponsor.FullName},</p>
        <p>Your sponsorship request has been rejected.</p>
        {(string.IsNullOrWhiteSpace(reason) ? "" : $"<p>Reason: {reason}</p>")}
        <p>Thank you for your interest in supporting our mission.</p>";

        await auditService.LogAsync(AuditActions.SponsorshipRejected, AuditEntities.Sponsorship, sponsorship.Id,
            string.IsNullOrWhiteSpace(reason) ? "Rejected without a reason." : $"Reason: {reason}");

        BackgroundJob.Schedule<IEmailService>(service => service.SendEmailAsync(sponsorship.Sponsor.Email, "Sponsorship Rejected", emailBody),
      TimeSpan.FromSeconds(11)
  );

    }

    public async Task PauseOverdueSponsorshipsAsync()
    {
        var jordanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman");

        var todayInJordan = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.UtcNow,
            jordanTimeZone
        );

        var overdueDate = todayInJordan.AddDays(-15);

        var sponsorships = await sponsorshipRepository
            .GetOverdueSponsorshipsAsync(overdueDate);

        // Update Sponsorship Status
        foreach (var sponsorship in sponsorships)
        {
            sponsorship.Status = SponsorshipStatus.Paused;
        }

        await sponsorshipRepository.SaveChangesAsync();

        // Create Notifications and Schedule Emails
        foreach (var sponsorship in sponsorships)
        {
            var caseOfficer = sponsorship.Beneficiary.CreatedBy;

            // Sponsor In-App Notification
            await notificationService.CreateNotificationAsync(new Notification
            {
                UserId = sponsorship.SponsorId,
                Title = "Sponsorship Paused",
                Message = "Your sponsorship has been paused because the payment is more than 15 days overdue.",
                IsRead = false
            });

            // Case Officer In-App Notification
            await notificationService.CreateNotificationAsync(new Notification
            {
                UserId = caseOfficer.Id,
                Title = "Sponsorship Paused",
                Message = $"The sponsorship for {sponsorship.Beneficiary.FullName} has been paused because the payment is more than 15 days overdue.",
                IsRead = false
            });

            // Sponsor Email
            var sponsorEmailBody = $@"
        <h2>Sponsorship Paused</h2>
        <p>Hello {sponsorship.Sponsor.FullName},</p>
        <p>Your sponsorship payment is more than 15 days overdue.</p>
        <p>Please complete your outstanding payment to reactivate your sponsorship.</p>
        <p>Thank you for your understanding.</p>";

            BackgroundJob.Schedule<IEmailService>(
                service => service.SendEmailAsync(
                    sponsorship.Sponsor.Email,
                    "Sponsorship Paused",
                    sponsorEmailBody
                ),
                TimeSpan.FromSeconds(sponsorships.IndexOf(sponsorship) * 22)
            );

            // Case Officer Email
            var officerEmailBody = $@"
        <h2>Sponsorship Paused</h2>
        <p>Hello {caseOfficer.FullName},</p>
        <p>The sponsorship for {sponsorship.Beneficiary.FullName} has been paused.</p>
        <p>The sponsor's payment is more than 15 days overdue.</p>";

            BackgroundJob.Schedule<IEmailService>(
                service => service.SendEmailAsync(
                    caseOfficer.Email,
                    "Sponsorship Paused",
                    officerEmailBody
                ),
                TimeSpan.FromSeconds(sponsorships.IndexOf(sponsorship) * 22 + 11)
            );
        }
    }


    public async Task<List<SponsorshipRequestDto>> GetSponsorshipRequestsAsync()
    {
        var requests = await sponsorshipRepository.GetSponsorshipRequestsAsync();

        return requests.Select(s => new SponsorshipRequestDto(s.Id, s.BeneficiaryId, s.Beneficiary.FullName, s.Beneficiary.PhotoUrl, s.SponsorId, s.Sponsor.FullName,
            s.Sponsor.Email, s.MonthlyAmount, s.Beneficiary.MonthlyNeed, s.RequestedAt)).ToList();
    }

    private const int MaxPageSize = 50;

    public async Task<PagedResultDto<StaffSponsorshipDto>> GetAllSponsorshipsAsync(
        SponsorshipStatus? status,
        int pageNumber,
        int pageSize)
    {
        if (status.HasValue && !Enum.IsDefined(status.Value))
            throw new ArgumentException("Invalid sponsorship status value.");

        var normalizedPageNumber = pageNumber < 1 ? 1 : pageNumber;
        var normalizedPageSize = pageSize < 1 ? 10 : Math.Min(pageSize, MaxPageSize);

        var (items, totalCount) = await sponsorshipRepository.GetAllSponsorshipsAsync(
            status,
            normalizedPageNumber,
            normalizedPageSize);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)normalizedPageSize);

        var mappedItems = items.Select(s => s.ToStaffDto()).ToList();

        return new PagedResultDto<StaffSponsorshipDto>(
            Items: mappedItems,
            PageNumber: normalizedPageNumber,
            PageSize: normalizedPageSize,
            TotalCount: totalCount,
            TotalPages: totalPages,
            HasPreviousPage: normalizedPageNumber > 1,
            HasNextPage: normalizedPageNumber < totalPages
        );
    }
    public async Task<List<SponsorSponsorshipDto>> GetSponsorshipsBySponsorIdAsync(int sponsorId, SponsorshipStatus? status)
    {
        var sponsorships = await sponsorshipRepository.GetSponsorshipsBySponsorIdAsync(sponsorId, status);

        return sponsorships.Select(s => s.ToDto()).ToList();
    }
    public async Task EndSponsorshipAsync(int userId, int sponsorshipId, bool isCaseOfficer)
    {
        var sponsorship = await sponsorshipRepository.GetSponsorshipRequestByIdAsync(sponsorshipId)
            ?? throw new NotFoundException("Sponsorship not found.");

        if (!isCaseOfficer && sponsorship.SponsorId != userId)
            throw new ForbiddenException("You are not allowed to end this sponsorship.");

        if (sponsorship.Status != SponsorshipStatus.Active && sponsorship.Status != SponsorshipStatus.Paused)
            throw new ConflictException("Only active or paused sponsorships can be ended.");

        sponsorship.Status = SponsorshipStatus.Ended;
        sponsorship.EndDate = DateTime.UtcNow;
        sponsorship.Beneficiary.Status = BeneficiaryStatus.Waiting;

        await sponsorshipRepository.SaveChangesAsync();
    }



}