namespace PaymentManagment.Domain.DTOs
{
    public class InvoiceDto
    {
        public Guid InvoiceId { get; set; }
        public Guid PaymentId { get; set; }
        public DateTime IssuedDate { get; set; }
        public string Details { get; set; } // JSON or structured description

    }
}
