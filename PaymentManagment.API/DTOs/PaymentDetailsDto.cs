namespace PaymentManagment.API.DTOs
{
    public class PaymentDetailsDto
    {
        public Guid PaymentId { get; set; }
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public string ReferenceId { get; set; }
        public InvoiceDto Invoice { get; set; }
        public IEnumerable<RefundResponseDto> Refunds { get; set; }
    }

}
