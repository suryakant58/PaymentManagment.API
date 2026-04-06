using PaymentManagment.Domain.Enums;

namespace PaymentManagment.Domain.DTOs
{
    public class RefundResponseDto
    {
        public Guid RefundId { get; set; }
        public RefundStatus Status { get; set; }
        public string Message { get; set; }
    }

}
