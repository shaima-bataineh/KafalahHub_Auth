using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Repository
{
    public interface IReportRepository
    {
        Task<List<Donation>> GetPaidDonationAsync(DateTime fromUtc, DateTime toExclusiveUtc);
    }
}
