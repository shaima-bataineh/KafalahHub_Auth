using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Repository
{
    public interface IReportRepository
    {
        Task<List<Donation>> GetPaidDonationsAsync(DateTime fromUtc, DateTime toExclusiveUtc);
    }
}
