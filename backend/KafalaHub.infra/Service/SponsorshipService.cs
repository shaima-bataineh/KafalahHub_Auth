
using FluentValidation;
using KafalaHub.Core.DTOs;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;

namespace KafalaHub.infra.Service;

public class SponsorshipService( ISponsorshipRepository sponsorshipRepository,IValidator<CreateSponsorshipRequestDto> createValidator): ISponsorshipService
{
    public async Task CreateSponsorshipRequestAsync(int sponsorId,CreateSponsorshipRequestDto request)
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
}