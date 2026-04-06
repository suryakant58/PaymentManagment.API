namespace PaymentManagment.Domain.DTOs
{
    public class PaymentSummaryDto
    {
        public Guid PaymentId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public DateTime TransactionDate { get; set; }
    }

}
