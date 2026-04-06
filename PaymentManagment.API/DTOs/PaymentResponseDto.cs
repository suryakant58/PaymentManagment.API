using PaymentManagment.API.Enums;

namespace PaymentManagment.API.DTOs
{
    public class PaymentResponseDto
    {
        public Guid PaymentId { get; set; }
        public PaymentStatus Status { get; set; }
        public string ReferenceId { get; set; }
        public string Message { get; set; }
    }

}
