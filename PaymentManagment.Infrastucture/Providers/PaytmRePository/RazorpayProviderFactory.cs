using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.Extensions.Configuration;
using PaymentManagment.Infrastucture.Providers.Interfaces;
namespace PaymentManagment.Infrastucture.Providers.PaytmRePository
{

    namespace PaymentManagement.Infrastructure.Providers.Razorpay
    {
        public class RazorpayProviderFactory : IPaymentProviderFactory
        {
            private readonly IConfiguration _config;

            public RazorpayProviderFactory(IConfiguration config)
            {
                _config = config;
            }

            public IPaymentProvider CreateProvider()
            {
                var key = _config["PaymentProvider:Razorpay:Key"];
                var secret = _config["PaymentProvider:Razorpay:Secret"];
                return new RazorpayProvider(key, secret);
            }
        }
    }
}
