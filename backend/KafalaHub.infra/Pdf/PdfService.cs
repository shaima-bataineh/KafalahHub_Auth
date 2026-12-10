using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Reports;
using KafalaHub.Core.Service;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace KafalaHub.infra.Pdf
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateDonationReceipt(DonationReceiptDto receipt)
        {
var formattedAmount = $"{receipt.Amount.ToString("N2", CultureInfo.InvariantCulture)} {receipt.Currency}";
            var formattedDate = receipt.PaidAtUtc.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(11).FontColor(Colors.Grey.Darken3));

                    // 1. Header
                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(left =>
                            {
                                left.Item().Text("KafalaHub")
                                    .FontSize(22).Bold().FontColor(Colors.Teal.Darken2);
                                left.Item().Text("Orphan Sponsorship & Donations Platform")
                                    .FontSize(10).FontColor(Colors.Grey.Darken1);
                            });

                            row.RelativeItem().AlignRight().Column(right =>
                            {
                                right.Item().AlignRight().Text("OFFICIAL DONATION RECEIPT")
                                    .FontSize(13).Bold().FontColor(Colors.Grey.Darken3);
                                right.Item().AlignRight().Text($"Receipt #: {receipt.ReceiptNumber}")
                                    .FontSize(10).FontColor(Colors.Grey.Darken1);
                                right.Item().AlignRight().Text($"Date: {formattedDate}")
                                    .FontSize(10).FontColor(Colors.Grey.Darken1);
                            });
                        });

                        col.Item().PaddingTop(12).LineHorizontal(1.5f).LineColor(Colors.Teal.Darken2);
                    });

                    // 2. Content
                    page.Content().PaddingVertical(25).Column(col =>
                    {
                        col.Spacing(18);

                        // Sponsor Information Box
                        col.Item()
                            .Background(Colors.Grey.Lighten4)
                            .Border(1).BorderColor(Colors.Grey.Lighten2)
                            .Padding(14)
                            .Column(box =>
                            {
                                box.Spacing(4);
                                box.Item().Text("RECEIVED FROM")
                                    .FontSize(9).Bold().FontColor(Colors.Teal.Darken2);
                                box.Item().Text(receipt.SponsorName)
                                    .FontSize(13).Bold();
                                box.Item().Text(receipt.SponsorEmail)
                                    .FontSize(10).FontColor(Colors.Grey.Darken1);
                            });

                        // Donation Details Table
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(3);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCellStyle).Text("Item").Bold().FontColor(Colors.White);
                                header.Cell().Element(HeaderCellStyle).Text("Details").Bold().FontColor(Colors.White);
                            });

                            AddDetailRow(table, "Donation ID", $"#{receipt.DonationId}");
                            AddDetailRow(table, "Donation Type", receipt.DonationType);
                            AddDetailRow(table, receipt.TargetLabel, receipt.TargetValue);
                            AddDetailRow(table, "Payment Status", "Paid");
                            AddDetailRow(table, "PayPal Reference", receipt.GatewayReference);
                            AddDetailRow(table, "Payment Date", formattedDate);
                        });

                        // Total Amount Highlight
                        col.Item().AlignRight()
                            .Width(240)
                            .Background(Colors.Teal.Lighten5)
                            .Border(1).BorderColor(Colors.Teal.Darken2)
                            .Padding(12)
                            .Row(row =>
                            {
                                row.RelativeItem().Text("Total Paid:")
                                    .FontSize(12).Bold().FontColor(Colors.Teal.Darken3);
                                row.RelativeItem().AlignRight().Text(formattedAmount)
                                    .FontSize(14).Bold().FontColor(Colors.Teal.Darken3);
                            });

                        // Confirmation Note
                        col.Item().PaddingTop(10).Text(
                            "Thank you for your generous contribution. This receipt confirms that your payment has been verified and recorded by KafalaHub.")
                            .FontSize(10).Italic().FontColor(Colors.Grey.Darken1);
                    });

                    // 3. Footer
                    page.Footer().Column(col =>
                    {
                        col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        col.Item().PaddingTop(6).Row(row =>
                        {
                            row.RelativeItem().Text(
                                $"Generated electronically by KafalaHub on {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC")
                                .FontSize(8).FontColor(Colors.Grey.Medium);

                            row.ConstantItem(90).AlignRight().Text(text =>
                            {
                                text.DefaultTextStyle(x => x.FontSize(8).FontColor(Colors.Grey.Medium));
                                text.Span("Page ");
                                text.CurrentPageNumber();
                                text.Span(" of ");
                                text.TotalPages();
                            });
                        });
                    });
                });
            });

            return document.GeneratePdf();        }
        private static IContainer HeaderCellStyle(IContainer container) =>
            container
                .Background(Colors.Teal.Darken2)
                .PaddingVertical(8)
                .PaddingHorizontal(10);

        private static IContainer DataCellStyle(IContainer container) =>
            container
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten2)
                .PaddingVertical(8)
                .PaddingHorizontal(10);

        private static void AddDetailRow(TableDescriptor table, string label, string value)
        {
            table.Cell().Element(DataCellStyle).Text(label).SemiBold();
            table.Cell().Element(DataCellStyle).Text(value);
        }

        /////////////////////////////////////////////////////////////////////
        public byte[] GenerateDonationsReport(DonationsReportDto report)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(35);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(9.5f).FontColor(Colors.Grey.Darken3));

                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(left =>
                            {
                                left.Item().Text("KafalaHub").FontSize(20).Bold().FontColor(Colors.Teal.Darken2);
                                left.Item().Text("Orphan Sponsorship & Donations Platform")
                                    .FontSize(9).FontColor(Colors.Grey.Darken1);
                            });
                            row.RelativeItem().AlignRight().Column(right =>
                            {
                                right.Item().AlignRight().Text("DONATIONS REPORT").FontSize(13).Bold();
                                right.Item().AlignRight()
                                    .Text($"Period: {report.From:yyyy-MM-dd} to {report.To:yyyy-MM-dd}")
                                    .FontSize(9).FontColor(Colors.Grey.Darken1);
                            });
                        });
                        col.Item().PaddingTop(10).LineHorizontal(1.5f).LineColor(Colors.Teal.Darken2);
                    });

                    page.Content().PaddingVertical(15).Column(col =>
                    {
                        col.Spacing(12);

                        col.Item().Background(Colors.Grey.Lighten4).Padding(10).Row(row =>
                        {
                            row.RelativeItem().Text($"Paid donations: {report.Rows.Count}").SemiBold();
                            row.RelativeItem().AlignRight()
                                .Text($"Total: {report.Total.ToString("N2", CultureInfo.InvariantCulture)} JOD")
                                .Bold().FontColor(Colors.Teal.Darken3);
                        });

                        if (report.Rows.Count == 0)
                        {
                            col.Item().PaddingTop(10).Text("No paid donations in this period.").Italic();
                            return;
                        }

                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2.2f);   // date
                                columns.RelativeColumn(3);      // sponsor
                                columns.RelativeColumn(3.8f);   // child / category
                                columns.RelativeColumn(2);      // amount
                                columns.RelativeColumn(3);      // gateway reference
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(ReportHeaderCell).Text("Date").Bold().FontColor(Colors.White);
                                header.Cell().Element(ReportHeaderCell).Text("Sponsor").Bold().FontColor(Colors.White);
                                header.Cell().Element(ReportHeaderCell).Text("Child / Category").Bold().FontColor(Colors.White);
                                header.Cell().Element(ReportHeaderCell).AlignRight().Text("Amount (JOD)").Bold().FontColor(Colors.White);
                                header.Cell().Element(ReportHeaderCell).Text("Gateway reference").Bold().FontColor(Colors.White);
                            });

                            foreach (var r in report.Rows)
                            {
                                table.Cell().Element(ReportDataCell).Text(r.PaidAtUtc.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
                                table.Cell().Element(ReportDataCell).Text(r.SponsorName);
                                table.Cell().Element(ReportDataCell).Text(r.Target);
                                table.Cell().Element(ReportDataCell).AlignRight().Text(r.Amount.ToString("N2", CultureInfo.InvariantCulture));
                                table.Cell().Element(ReportDataCell).Text(r.GatewayReference);
                            }
                        });
                    });

                    page.Footer().Column(col =>
                    {
                        col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                        col.Item().PaddingTop(6).Row(row =>
                        {
                            row.RelativeItem().Text(
                                $"Generated by KafalaHub on {report.GeneratedAtUtc:yyyy-MM-dd HH:mm} UTC (times shown in UTC)")
                                .FontSize(8).FontColor(Colors.Grey.Medium);

                            row.ConstantItem(90).AlignRight().Text(text =>
                            {
                                text.DefaultTextStyle(x => x.FontSize(8).FontColor(Colors.Grey.Medium));
                                text.Span("Page ");
                                text.CurrentPageNumber();
                                text.Span(" of ");
                                text.TotalPages();
                            });
                        });
                    });
                });
            });

            return document.GeneratePdf();
        }

        private static IContainer ReportHeaderCell(IContainer container) =>
            container.Background(Colors.Teal.Darken2).PaddingVertical(6).PaddingHorizontal(6);

        private static IContainer ReportDataCell(IContainer container) =>
            container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5).PaddingHorizontal(6);

    }
}
