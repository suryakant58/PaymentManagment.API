//using PaymentManagment.API.DTOs;
using PaymentManagment.Domain.DTOs;

namespace PaymentManagement.Application.Interfaces
{
    public interface IPaymentService
    {
        // 1. Initiate a new payment
        Task<PaymentResponseDto> InitiatePaymentAsync(PaymentRequestDto request);

        // 2. Verify payment status with provider (e.g., Razorpay, Paytm)
        Task<PaymentResponseDto> VerifyPaymentAsync(Guid paymentId);

        // 3. Process a refund request
        Task<RefundResponseDto> ProcessRefundAsync(RefundRequestDto request);

        // 4. Get payment details (including invoice/refunds)
        Task<PaymentDetailsDto> GetPaymentDetailsAsync(Guid paymentId);

        // 5.Generate invoice for a payment
        Task<InvoiceDto> GenerateInvoiceAsync(Guid paymentId, string details);

        // 6. List all payments for a user
        Task<IEnumerable<PaymentSummaryDto>> GetPaymentsByUserAsync(Guid userId);

        // 7. List all payments for a course
        Task<IEnumerable<PaymentSummaryDto>> GetPaymentsByCourseAsync(Guid courseId);
    }
}