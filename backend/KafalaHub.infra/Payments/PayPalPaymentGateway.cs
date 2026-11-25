using KafalaHub.Core.DTOs;
using KafalaHub.Core.Payments;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace KafalaHub.infra.Payments
{
    public class PayPalPaymentGateway(HttpClient httpClient, IConfiguration configuration) : IPaymentGateway
    {
        public async Task<bool> CaptureOrderAsync(string orderId)
        {
            //try
            //{
                var token = await GetAccessTokenAsync();
                var request = new HttpRequestMessage(HttpMethod.Post, $"/v2/checkout/orders/{orderId}/capture");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                request.Content = new StringContent("{}", Encoding.UTF8, "application/json");
                var response = await httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    return false;
                }
                var content = await response.Content.ReadAsStringAsync();
                var jsonDocument = JsonDocument.Parse(content);
                var status = jsonDocument.RootElement.GetProperty("status").GetString();
                return status == "COMPLETED";
            //}
            //catch (Exception)
            //{
            //    return false;
            //}
        }

        public async Task<CreateOrderResultDto> CreateOrderAsync(decimal amountInUsd)
        {
            var ReturnUrl = configuration["PayPal:ReturnUrl"];
            var CancelUrl = configuration["PayPal:CancelUrl"];


            var token = await GetAccessTokenAsync();
            var payload = new
            {
                intent = "CAPTURE",
                purchase_units = new[]
                {
            new
            {
                amount = new
                {
                    currency_code = "USD",
                    value = amountInUsd.ToString("F2", CultureInfo.InvariantCulture)
                }
            }
        },
                application_context = new
                {
                    return_url = ReturnUrl,
                    cancel_url = CancelUrl
                }
            };
            var request = new HttpRequestMessage(HttpMethod.Post, "/v2/checkout/orders");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var jsonDocument = JsonDocument.Parse(content);
            var orderId = jsonDocument.RootElement.GetProperty("id").GetString()!;
            string approvalLink = string.Empty;
            var links = jsonDocument.RootElement.GetProperty("links").EnumerateArray();
            foreach (var link in links)
            {
                if (link.GetProperty("rel").GetString() == "approve")
                {
                    approvalLink = link.GetProperty("href").GetString()!;
                    break;
                }
            }
            return new CreateOrderResultDto(orderId, approvalLink);
        }

        private async Task<string> GetAccessTokenAsync()
        {
            var clientId = configuration["PayPal:ClientId"];
            var secret = configuration["PayPal:Secret"];
            var authString = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{secret}"));
            var request = new HttpRequestMessage(HttpMethod.Post, "/v1/oauth2/token");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authString);
            request.Content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "client_credentials")
            });
            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync();
            var jsonDocument = JsonDocument.Parse(content);
            return jsonDocument.RootElement.GetProperty("access_token").GetString()!;

        }


    }
}
