using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Repository
{
    public interface ISponsorshipRepository
    {
        Task<Beneficiary?> GetBeneficiaryByIdAsync(int beneficiaryId);

        Task AddAsync(Sponsorship sponsorship);

        Task SaveChangesAsync();

    }
}
