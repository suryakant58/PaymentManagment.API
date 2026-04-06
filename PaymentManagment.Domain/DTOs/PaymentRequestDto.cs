using PaymentManagment.Domain.Enums;

namespace PaymentManagment.Domain.DTOs
{
    public class PaymentRequestDto
    {
        public Guid UserId { get; set; }
        public Guid CourseId { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public PaymentMethod Method { get; set; }
    }

}
