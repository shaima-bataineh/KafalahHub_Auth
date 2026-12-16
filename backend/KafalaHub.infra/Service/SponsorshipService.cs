using FluentValidation;
using Hangfire;
using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Sponsorship;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using Microsoft.Extensions.Logging;

namespace KafalaHub.infra.Service;

public class SponsorshipService(ISponsorshipRepository sponsorshipRepository, IValidator<CreateSponsorshipRequestDto> createValidator, INotificationService notificationService,IEmailService emailService,
    ILogger<SponsorshipService> logger) : ISponsorshipService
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

        var sponsorship = request.ToEntity(sponsorId);

        await sponsorshipRepository.AddAsync(sponsorship);
        await sponsorshipRepository.SaveChangesAsync();
    }
    public async Task ApproveSponsorshipRequestAsync(int sponsorshipId)
    {
        var sponsorship = await sponsorshipRepository.GetSponsorshipRequestByIdAsync(sponsorshipId)
            ?? throw new NotFoundException("Sponsorship request not found.");

        if (sponsorship.Status != SponsorshipStatus.Requested)
            throw new ConflictException("Only requested sponsorships can be approved.");

        var hasActiveSponsorship = await sponsorshipRepository.HasActiveSponsorshipAsync(sponsorship.BeneficiaryId);

        if (hasActiveSponsorship)
            throw new ConflictException("Beneficiary already has an active sponsorship.");

        var decisionDate = DateTime.UtcNow;

        sponsorship.Status = SponsorshipStatus.Active;
        sponsorship.DecisionAt = decisionDate;
        sponsorship.StartDate = decisionDate;
        sponsorship.NextDueDate = decisionDate;
        sponsorship.Beneficiary.Status = BeneficiaryStatus.Sponsored;

        await sponsorshipRepository.SaveChangesAsync();

        // Create In-App Notification
        await notificationService.CreateNotificationAsync(new Notification
        {
            UserId = sponsorship.SponsorId,
            Title = "Sponsorship Approved",
            Message = "Your sponsorship request has been approved.",
            IsRead = false
        });

        // Send Email in Background using Hangfire
        var emailBody = $@"
        <h2>Sponsorship Approved</h2>
        <p>Hello {sponsorship.Sponsor.FullName},</p>
        <p>Your sponsorship request has been approved successfully.</p>
        <p>Thank you for supporting our mission.</p>";

        BackgroundJob.Schedule<IEmailService>(service => service.SendEmailAsync( sponsorship.Sponsor.Email,"Sponsorship Approved",emailBody),
        TimeSpan.FromSeconds(11)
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

        BackgroundJob.Schedule<IEmailService>( service => service.SendEmailAsync(sponsorship.Sponsor.Email,"Sponsorship Rejected",emailBody),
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
            await notificationService.CreateNotificationAsync(new Notification
            {
                UserId = sponsorship.SponsorId,
                Title = "Sponsorship Paused",
                Message = "Your sponsorship has been paused because the payment is more than 15 days overdue.",
                IsRead = false
            });

            var emailBody = $@"
        <h2>Sponsorship Paused</h2>
        <p>Hello {sponsorship.Sponsor.FullName},</p>
        <p>Your sponsorship payment is more than 15 days overdue.</p>
        <p>Please complete your outstanding payment to reactivate your sponsorship.</p>
        <p>Thank you for your understanding.</p>";

            BackgroundJob.Schedule<IEmailService>(
                service => service.SendEmailAsync(
                    sponsorship.Sponsor.Email,
                    "Sponsorship Paused",
                    emailBody
                ),
                TimeSpan.FromSeconds(sponsorships.IndexOf(sponsorship) * 11)
            );
        }
    }
    public async Task<List<SponsorSponsorshipDto>> GetSponsorshipsBySponsorIdAsync(int sponsorId, SponsorshipStatus? status)
    {
        var sponsorships = await sponsorshipRepository.GetSponsorshipsBySponsorIdAsync( sponsorId, status);

        return sponsorships.Select(s => s.ToDto()).ToList();
    }
    public async Task EndSponsorshipAsync(int userId, int sponsorshipId, bool isCaseOfficer)
    {
        var sponsorship = await sponsorshipRepository.GetSponsorshipRequestByIdAsync(sponsorshipId)
            ?? throw new NotFoundException("Sponsorship not found.");

        if (!isCaseOfficer && sponsorship.SponsorId != userId)
            throw new ForbiddenException("You are not allowed to end this sponsorship.");

        if (sponsorship.Status != SponsorshipStatus.Active &&sponsorship.Status != SponsorshipStatus.Paused)
            throw new ConflictException("Only active or paused sponsorships can be ended.");

        sponsorship.Status = SponsorshipStatus.Ended;
        sponsorship.EndDate = DateTime.UtcNow;
        sponsorship.Beneficiary.Status = BeneficiaryStatus.Waiting;

        await sponsorshipRepository.SaveChangesAsync();
    }



}