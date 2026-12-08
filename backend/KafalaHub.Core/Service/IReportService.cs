using KafalaHub.Core.DTOs.Reports;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Service
{
    public interface IReportService
    {
        Task<byte[]> GenerateDonationsReportAsync(DonationsReportRequest request);

    }
}
