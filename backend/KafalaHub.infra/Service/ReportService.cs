using FluentValidation;
using KafalaHub.Core.DTOs.Reports;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.infra.Service
{
    public class ReportService(
    IReportRepository repository,
    IPdfService pdfService,
    IValidator<DonationsReportRequest> validator) : IReportService
    {
        public async Task<byte[]> GenerateDonationsReportAsync(DonationsReportRequest request)
        {
            await validator.ValidateAndThrowAsync(request);

            // whole days, in UTC (same convention as the donation history filters)
            var fromUtc = DateTime.SpecifyKind(request.From.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);
            var toExclusiveUtc = DateTime.SpecifyKind(request.To.AddDays(1).ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);

            var donations = await repository.GetPaidDonationsAsync(fromUtc, toExclusiveUtc);

            var rows = donations.Select(d => new DonationsReportRowDto(
                d.PaidAt!.Value,
                d.Sponsor.FullName,
                d.Sponsorship is not null
                    ? $"{d.Sponsorship.Beneficiary.FullName} (sponsorship)"
                    : d.NeedCategory?.Name ?? "-",
                d.Amount,
                d.GatewayReference ?? "-")).ToList();

            var report = new DonationsReportDto(
                request.From, request.To, rows, rows.Sum(r => r.Amount), DateTime.UtcNow);

            return pdfService.GenerateDonationsReport(report);
        }
    }
}
