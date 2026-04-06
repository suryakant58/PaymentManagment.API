using PaymentManagment.Domain.Enums;

namespace PaymentManagment.Domain.DTOs
{
    public class PaymentDetailsDto
    {
        public Guid PaymentId { get; set; }
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public PaymentMethod Method { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime TransactionDate { get; set; }
        public string ReferenceId { get; set; }

        // Nested DTOs
        public InvoiceDto Invoice { get; set; }
        public IEnumerable<RefundResponseDto> Refunds { get; set; }

    }
}
