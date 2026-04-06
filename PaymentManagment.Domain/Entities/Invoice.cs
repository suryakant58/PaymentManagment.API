using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentManagment.Domain.Entities
{
    public class Invoice
    {
        public Guid InvoiceId { get; private set; }
        public Guid PaymentId { get; private set; }
        public Payment Payment { get; private set; }
        public DateTime IssuedDate { get; private set; }
        public string Details { get; private set; }

        // Constructor
        public Invoice(Guid paymentId, string details)
        {
            InvoiceId = Guid.NewGuid();
            PaymentId = paymentId != Guid.Empty ? paymentId : throw new ArgumentException("PaymentId cannot be empty");
            IssuedDate = DateTime.UtcNow;
            Details = !string.IsNullOrWhiteSpace(details) ? details : throw new ArgumentNullException(nameof(details));
        }
    }
}

