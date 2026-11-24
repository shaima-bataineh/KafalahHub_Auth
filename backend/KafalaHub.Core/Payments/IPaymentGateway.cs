using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Payments
{
    public interface IPaymentGateway
    {

        Task<CreateOrderResultDto> CreateOrderAsync(decimal amountInUsd);

        Task<bool> CaptureOrderAsync(string orderId);

    }
}







