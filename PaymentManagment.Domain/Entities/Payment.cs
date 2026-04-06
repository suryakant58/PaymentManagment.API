using PaymentManagment.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentManagment.Domain.Entities
{
    public class Payment
    {
        public Guid PaymentId { get; private set; }
        public Guid UserId { get; private set; }
        public Guid CourseId { get; private set; }
        public decimal Amount { get; private set; }
        public string Currency { get; private set; }
        public PaymentMethod Method { get; private set; }
        public PaymentStatus Status { get; private set; }
        public DateTime TransactionDate { get; private set; }
        public string ReferenceId { get; private set; }

        // Navigation
        public Invoice Invoice { get; private set; }
        private readonly List<Refund> _refunds = new();
        public IReadOnlyCollection<Refund> Refunds => _refunds.AsReadOnly();

        // Constructor enforces invariants
        public Payment(Guid userId, Guid courseId, decimal amount, string currency, PaymentMethod method)
        {
            PaymentId = Guid.NewGuid();
            UserId = userId != Guid.Empty ? userId : throw new ArgumentException("UserId cannot be empty");
            CourseId = courseId != Guid.Empty ? courseId : throw new ArgumentException("CourseId cannot be empty");
            Amount = amount > 0 ? amount : throw new ArgumentException("Amount must be positive");
            Currency = !string.IsNullOrWhiteSpace(currency) ? currency : throw new ArgumentNullException(nameof(currency));
            Method = method;
            Status = PaymentStatus.Pending;
            TransactionDate = DateTime.UtcNow;
            ReferenceId = Guid.NewGuid().ToString();
        }

        // Behavior methods
        public void MarkAsSuccess()
        {
            if (Status == PaymentStatus.Pending)
                Status = PaymentStatus.Success;
        }

        public void MarkAsFailed()
        {
            if (Status == PaymentStatus.Pending)
                Status = PaymentStatus.Failed;
        }

        public void MarkAsRefunded()
        {
            if (Status == PaymentStatus.Success)
                Status = PaymentStatus.Refunded;
        }
        public void AttachInvoice(Invoice invoice)
        {
            Invoice = invoice ?? throw new ArgumentNullException(nameof(invoice));
        }

        public void AddRefund(Refund refund)
        {
            if (refund == null) throw new ArgumentNullException(nameof(refund));
            _refunds.Add(refund);
        }
    }


}

