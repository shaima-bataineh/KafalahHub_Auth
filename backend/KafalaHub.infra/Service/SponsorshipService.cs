using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;
using DalilAcademy.Core.Exceptions;
using FluentValidation;

namespace KafalaHub.infra.Service
{
    public class SponsorshipService : ISponsorshipService
    {
        private readonly ISponsorshipRepository _repository;

        public SponsorshipService(ISponsorshipRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateSponsorshipRequestAsync(int sponsorId,CreateSponsorshipRequestDto request)
        {
            var beneficiary = await _repository.GetBeneficiaryByIdAsync(request.BeneficiaryId);

            if (beneficiary == null)
                throw new NotFoundException("Beneficiary not found.");

            if (beneficiary.Status != BeneficiaryStatus.Waiting)
                throw new ConflictException("Beneficiary is not available for sponsorship.");

            if (request.MonthlyAmount < beneficiary.MonthlyNeed)
                throw new ValidationException("Monthly amount must be equal to or greater than the beneficiary's monthly need.");

            var sponsorship = new Sponsorship
            {
                BeneficiaryId = request.BeneficiaryId,
                SponsorId = sponsorId,
                MonthlyAmount = request.MonthlyAmount,
                Status = SponsorshipStatus.Requested,
                RequestedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(sponsorship);
            await _repository.SaveChangesAsync();
        }
    }
}
