using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentManagment.Infrastucture.Providers.Interfaces
{
    public interface IPaymentProviderFactory
    {
        IPaymentProvider CreateProvider();
    }

}
