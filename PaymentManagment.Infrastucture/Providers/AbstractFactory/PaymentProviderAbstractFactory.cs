using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentManagment.Infrastucture.Providers.AbstractFactory
{
    using Microsoft.Extensions.Configuration;
    using PaymentManagement.Infrastructure.Providers;
    //using PaymentManagement.Infrastructure.Providers.Paytm;
    //using PaymentManagement.Infrastructure.Providers.PhonePe;
   // using PaymentManagement.Infrastructure.Providers.Razorpay;
    using PaymentManagment.Infrastucture.Providers.Interfaces;
    using PaymentManagment.Infrastucture.Providers.PaytmRePository.PaymentManagement.Infrastructure.Providers.Razorpay;

    namespace PaymentManagement.Infrastructure.Providers
    {
        public static class PaymentProviderAbstractFactory
        {
            public static IPaymentProvider CreateProvider(string providerType, IConfiguration config)
            {
                return providerType switch
                {
                    "Razorpay" => new RazorpayProviderFactory(config).CreateProvider(),
                    //"PhonePe" => new PhonePeProviderFactory(config).CreateProvider(),
                    //"Paytm" => new PaytmProviderFactory(config).CreateProvider(),
                    _ => throw new NotSupportedException($"Provider {providerType} not supported")
                };
            }
        }
    }
}
