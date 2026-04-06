using PaymentManagment.API.Enums;

namespace PaymentManagment.API.DTOs
{
    public class RefundResponseDto
    {
        public Guid RefundId { get; set; }
        public RefundStatus Status { get; set; }
        public string Message { get; set; }
    }

}
