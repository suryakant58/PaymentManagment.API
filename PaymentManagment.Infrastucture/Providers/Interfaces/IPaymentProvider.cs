using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentManagment.Infrastucture.Providers.Interfaces
{
    public interface IPaymentProvider
    {
        Task<string> InitiatePaymentAsync(Guid paymentId, decimal amount, string currency, string description);
        Task<bool> VerifyPaymentAsync(string referenceId);
        Task<bool> RefundPaymentAsync(string referenceId, decimal amount);
    }

}
