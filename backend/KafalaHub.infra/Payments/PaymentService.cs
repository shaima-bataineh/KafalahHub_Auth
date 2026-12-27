using FluentValidation;
using Hangfire;
using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Exceptions;
using KafalaHub.Core.Mappings;
using KafalaHub.Core.Payments;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Globalization;

namespace KafalaHub.infra.Payments
{
    public class PaymentService(
        IDonationRepository donationRepository,
        ISponsorshipRepository sponsorshipRepository,
        INeedCategoryRepository needCategoryRepository,
        IPaymentGateway paymentGateway,
        IConfiguration configuration,
        IValidator<CreateCategoryDonationDto> donationValidator,
        INotificationService notificationService) : IPaymentService
    {
        private const decimal MinCategoryDonation = 10m;

        public async Task<CreatePaymentResponseDto> CreateCategoryDonationAsync(CreateCategoryDonationDto dto, int sponsorId)
        {


            if (sponsorId <= 0)
                throw new ArgumentException("SponsorId must be greater than zero.");
            await donationValidator.ValidateAndThrowAsync(dto);


            var categoryExists = await needCategoryRepository.ExistsAsync(dto.NeedCategoryId);
            if (!categoryExists)
                throw new NotFoundException($"Need category {dto.NeedCategoryId} was not found.");
            // if the   MonthlyAmount  stored in data base in Doller$   if Not should be convert it using carrency rate  

            //var amountInUsd = amount;   

            var rateString = configuration["PayPal:JodToUsdRate"];
            //var rate = decimal.Parse(rateString);
            //var amountInUsd = Math.Round(dto.Amount * rate, 2);

            if (!decimal.TryParse(rateString, NumberStyles.Number, CultureInfo.InvariantCulture, out var rate) || rate <= 0)
                throw new InvalidOperationException("PayPal:JodToUsdRate configuration is missing or invalid.");
            var amountInUsd = Math.Round(dto.Amount * rate, 2, MidpointRounding.AwayFromZero);
            var orderResult = await paymentGateway.CreateOrderAsync(amountInUsd);

            var donation = new Donation
            {
                SponsorId = sponsorId,
                SponsorshipId = null,
                NeedCategoryId = dto.NeedCategoryId,
                Amount = dto.Amount,
                Status = DonationStatus.Pending,
                GatewayReference = orderResult.OrderId,
            };
            await donationRepository.AddAsync(donation);

            return donation.ToDto(orderResult.ApprovalLink);
            //return new CreatePaymentResponseDto(
            //donation.Id,
            //donation.GatewayReference,
            //donation.Amount,
            //"USD",
            //orderResult.ApprovalLink);
        }


        public async Task<CreatePaymentResponseDto> CreateSponsorshipPaymentAsync(int sponsorshipId, int sponsorId)
        {


            if (sponsorshipId <= 0)
                throw new ArgumentException("SponsorshipId must be greater than zero.");

            if (sponsorId <= 0)
                throw new ArgumentException("SponsorId must be greater than zero.");
            var sponsorship = await sponsorshipRepository.GetByIdAsync(sponsorshipId)
?? throw new NotFoundException($"Sponsorship {sponsorshipId} was not found.");
            if (sponsorship.SponsorId != sponsorId)
                throw new ForbiddenException("You can only pay for your own sponsorships.");

            if (sponsorship.Status != SponsorshipStatus.Active && sponsorship.Status != SponsorshipStatus.Paused)
                throw new ArgumentException("Only Active or Paused sponsorships can be paid.");
            // if the   MonthlyAmount  stored in data base in Doller$   if Not should be convert it using carrency rate  

            //var amountInUsd = sponsorship.MonthlyAmount;


            var rateString = configuration["PayPal:JodToUsdRate"];
            var rate = decimal.Parse(rateString);
            var amountInUsd = Math.Round(sponsorship.MonthlyAmount * rate, 2);

            var orderResult = await paymentGateway.CreateOrderAsync(amountInUsd);
            var donation = new Donation
            {
                SponsorId = sponsorId,
                SponsorshipId = sponsorship.Id,
                NeedCategoryId = null,
                Amount = sponsorship.MonthlyAmount,
                Status = DonationStatus.Pending,
                GatewayReference = orderResult.OrderId,
            };
            await donationRepository.AddAsync(donation);
            return donation.ToDto(orderResult.ApprovalLink);

            //CreatePaymentResponseDto(
            //donation.Id,
            //donation.GatewayReference,
            //donation.Amount,
            //"USD",
            //orderResult.ApprovalLink);

        }

        public async Task<DonationResponseDto> CapturePaymentAsync(string orderId, int sponsorId)
        {

            if (string.IsNullOrWhiteSpace(orderId))
                throw new ArgumentException("OrderId is required.");

            if (sponsorId <= 0)
                throw new ArgumentException("SponsorId must be greater than zero.");

            var donation = await donationRepository.GetByGatewayReferenceAsync(orderId)
 ?? throw new NotFoundException($"Payment order '{orderId}' was not found.");

            if (donation.SponsorId != sponsorId)
                throw new ForbiddenException("You cannot capture another sponsor's payment.");

            if (donation.Status == DonationStatus.Paid)
                return donation.ToDto();

            if (donation.Status == DonationStatus.Failed)
                throw new ArgumentException("This payment has already failed. Please start a new payment.");
            bool isCompleted = await paymentGateway.CaptureOrderAsync(orderId);
            if (!isCompleted)
            {
                donation.Status = DonationStatus.Failed;
                await donationRepository.UpdateAsync(donation);
                throw new PaymentFailedException("PayPal capture failed or was not approved.");
            }

            donation.Status = DonationStatus.Paid;
            donation.PaidAt = DateTime.UtcNow;

            if (donation.Sponsorship is not null)
            {
                var sponsorship = donation.Sponsorship;
                sponsorship.NextDueDate = (sponsorship.NextDueDate ?? DateTime.UtcNow).AddMonths(1);

                if (sponsorship.Status == SponsorshipStatus.Paused)
                {
                    var daysOverdue = (DateTime.UtcNow - sponsorship.NextDueDate.Value).TotalDays;
                    if (daysOverdue <= 15)
                    {
                        sponsorship.Status = SponsorshipStatus.Active;
                    }
                }
            }
       
            await donationRepository.UpdateAsync(donation);

         
            await notificationService.CreateNotificationAsync(new Notification
            {
                UserId = donation.SponsorId,
                Title = "Payment Received",
                Message = "Your payment has been received successfully.",
                IsRead = false
            });

          
            var emailBody = $@"
             <h2>Payment Received</h2>
             <p>Hello {donation.Sponsor.FullName},</p>
             <p>Your payment of {donation.Amount} has been received successfully.</p>
             <p>Thank you for supporting our mission.</p>";

       
            BackgroundJob.Enqueue<IEmailService>( service => service.SendEmailAsync( donation.Sponsor.Email,"Payment Received", emailBody)
            );

            return donation.ToDto();
        }

    }
}
