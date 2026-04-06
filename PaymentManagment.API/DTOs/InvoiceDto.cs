namespace PaymentManagment.API.DTOs
{
    public class InvoiceDto
    {
        public Guid InvoiceId { get; set; }
        public Guid PaymentId { get; set; }
        public DateTime IssuedDate { get; set; }
        public string Details { get; set; }
    }

}
