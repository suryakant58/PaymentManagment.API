using PaymentManagment.Infrastucture.Providers.Interfaces;
using Razorpay.Api;
namespace PaymentManagment.Infrastucture.Providers.PaytmRePository
{

    
        public class RazorpayProvider : IPaymentProvider
        {
            private readonly string _key;
            private readonly string _secret;

            public RazorpayProvider(string key, string secret)
            {
                _key = key;
                _secret = secret;
            }

            public async Task<string> InitiatePaymentAsync(Guid paymentId, decimal amount, string currency, string description)
            {
                var client = new RazorpayClient(_key, _secret);

                var options = new Dictionary<string, object>
            {
                { "amount", (int)(amount * 100) }, // Razorpay expects paise
                { "currency", currency },
                { "receipt", paymentId.ToString() },
                { "payment_capture", 1 }
            };

                var order = client.Order.Create(options);
                return order["id"].ToString();
            }

            public async Task<bool> VerifyPaymentAsync(string referenceId)
            {
                var client = new RazorpayClient(_key, _secret);
                var payment = client.Payment.Fetch(referenceId);
                return payment["status"].ToString() == "captured";
            }

            public async Task<bool> RefundPaymentAsync(string referenceId, decimal amount)
            {
                var client = new RazorpayClient(_key, _secret);
                var payment = client.Payment.Fetch(referenceId);

                var refundOptions = new Dictionary<string, object>
            {
                { "amount", (int)(amount * 100) }
            };

                var refund = payment.Refund(refundOptions);
                return refund["status"].ToString() == "processed";
            }
        }
    
}
