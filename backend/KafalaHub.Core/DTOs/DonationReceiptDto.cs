namespace KafalaHub.Core.DTOs
{
    public record DonationReceiptDto(
          int DonationId,
          string ReceiptNumber,
          string SponsorName,
          string SponsorEmail,
          string DonationType,
          string TargetLabel,
          string TargetValue,
          decimal Amount,
          string Currency,
          string GatewayReference,
          DateTime PaidAtUtc
      );

    public record PdfFileDto(
        byte[] Content,
        string FileName
    );
}
