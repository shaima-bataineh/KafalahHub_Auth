using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.DTOs.Reports
{
    public record DonationsReportRequest(DateOnly From, DateOnly To);

    public record DonationsReportRowDto(
        DateTime PaidAtUtc,
        string SponsorName,
        string Target,            //child name (sponsorship) or need category
        decimal Amount,
        string GatewayReference);

    public record DonationsReportDto(
        DateOnly From,
        DateOnly To,
        List<DonationsReportRowDto> Rows,
        decimal Total,
        DateTime GeneratedAtUtc);

}
