using PaymentManagment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentManagment.Domain.Entities
{
    public class Refund
    {
        public Guid RefundId { get; private set; }
        public Guid PaymentId { get; private set; }
        public Payment Payment { get; private set; }
        public decimal Amount { get; private set; }
        public string Reason { get; private set; }
        public RefundStatus Status { get; private set; }
        public DateTime RequestedDate { get; private set; }

        // Constructor
        public Refund(Guid paymentId, decimal amount, string reason)
        {
            RefundId = Guid.NewGuid();
            PaymentId = paymentId != Guid.Empty ? paymentId : throw new ArgumentException("PaymentId cannot be empty");
            Amount = amount > 0 ? amount : throw new ArgumentException("Refund amount must be positive");
            Reason = !string.IsNullOrWhiteSpace(reason) ? reason : throw new ArgumentNullException(nameof(reason));
            Status = RefundStatus.Pending;
            RequestedDate = DateTime.UtcNow;
        }

        // Behavior methods
        public void Approve()
        {
            if (Status == RefundStatus.Pending)
                Status = RefundStatus.Approved;
        }

        public void Reject()
        {
            if (Status == RefundStatus.Pending)
                Status = RefundStatus.Rejected;
        }

        public void Complete()
        {
            if (Status == RefundStatus.Approved)
                Status = RefundStatus.Completed;
        }
    }
}