using Microsoft.Extensions.Configuration;
using PaymentManagement.Application.Interfaces;
//using PaymentManagment.API.DTOs;
using PaymentManagment.Domain.DTOs;
using PaymentManagment.Domain.Entities;
using PaymentManagment.Domain.Enums;
using PaymentManagment.Infrastucture.Providers.AbstractFactory.PaymentManagement.Infrastructure.Providers;
using PaymentManagment.Infrastucture.Providers.Interfaces;
using PaymentManagment.Infrastucture.Repositories.Interfaces;

namespace PaymentManagment.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IPaymentProvider _paymentProvider;

        public PaymentService(IPaymentRepository paymentRepository, IConfiguration config)
        {
            _paymentRepository = paymentRepository;

            var providerType = config["PaymentProvider:Type"]; // e.g. "Razorpay"
            _paymentProvider = PaymentProviderAbstractFactory.CreateProvider(providerType, config);
        }

        public Task<InvoiceDto> GenerateInvoiceAsync(Guid paymentId, string details)
        {
            throw new NotImplementedException();
        }

        public Task<PaymentDetailsDto> GetPaymentDetailsAsync(Guid paymentId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<PaymentSummaryDto>> GetPaymentsByCourseAsync(Guid courseId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<PaymentSummaryDto>> GetPaymentsByUserAsync(Guid userId)
        {
            throw new NotImplementedException();
        }

        public async Task<PaymentResponseDto> InitiatePaymentAsync(PaymentRequestDto request)
        {
            var payment = new Payment(request.UserId, request.CourseId, request.Amount, request.Currency, request.Method);
            await _paymentRepository.AddPaymentAsync(payment);

            var referenceId = await _paymentProvider.InitiatePaymentAsync(payment.PaymentId, payment.Amount, payment.Currency, "Course Payment");

            payment.MarkAsSuccess(); // Or keep pending until callback
            await _paymentRepository.UpdatePaymentAsync(payment);

            return new PaymentResponseDto
            {
                PaymentId = payment.PaymentId,
                Status = payment.Status,
                ReferenceId = referenceId,
                Message = $"Payment initiated via {request.Method}"
            };
        }

            // -------------------------
            // Refund Implementation
            // -------------------------
            public async Task<RefundResponseDto> ProcessRefundAsync(RefundRequestDto request)
            {
                var payment = await _paymentRepository.GetPaymentByIdAsync(request.PaymentId);

                if (payment == null || payment.Status != PaymentStatus.Success)
                {
                    return new RefundResponseDto
                    {
                        RefundId = Guid.Empty,
                        Status = RefundStatus.Rejected,
                        Message = "Refund not possible. Payment not found or not successful."
                    };
                }

                // Call provider refund API
                var providerResult = await _paymentProvider.RefundPaymentAsync(payment.ReferenceId, request.Amount);

                if (!providerResult)
                {
                    return new RefundResponseDto
                    {
                        RefundId = Guid.Empty,
                        Status = RefundStatus.Rejected,
                        Message = "Refund failed at provider."
                    };
                }

                // Create refund entity
                var refund = new Refund(payment.PaymentId, request.Amount, request.Reason);
                refund.Approve();
                refund.Complete();

                payment.MarkAsRefunded();
                payment.AddRefund(refund);

                await _paymentRepository.AddRefundAsync(refund);
                await _paymentRepository.UpdatePaymentAsync(payment);

                return new RefundResponseDto
                {
                    RefundId = refund.RefundId,
                    Status = refund.Status,
                    Message = "Refund processed successfully."
                };
            }

            // -------------------------
            // Verify Payment Implementation
            // -------------------------
            public async Task<PaymentResponseDto> VerifyPaymentAsync(Guid paymentId)
            {
                var payment = await _paymentRepository.GetPaymentByIdAsync(paymentId);

                if (payment == null)
                {
                    return new PaymentResponseDto
                    {
                        PaymentId = Guid.Empty,
                        Status = PaymentStatus.Failed,
                        ReferenceId = string.Empty,
                        Message = "Payment not found."
                    };
                }

                // Call provider verify API
                var providerResult = await _paymentProvider.VerifyPaymentAsync(payment.ReferenceId);

                if (providerResult)
                {
                    payment.MarkAsSuccess();
                    await _paymentRepository.UpdatePaymentAsync(payment);

                    return new PaymentResponseDto
                    {
                        PaymentId = payment.PaymentId,
                        Status = payment.Status,
                        ReferenceId = payment.ReferenceId,
                        Message = "Payment verified successfully."
                    };
                }
                else
                {
                    payment.MarkAsFailed();
                    await _paymentRepository.UpdatePaymentAsync(payment);

                    return new PaymentResponseDto
                    {
                        PaymentId = payment.PaymentId,
                        Status = payment.Status,
                        ReferenceId = payment.ReferenceId,
                        Message = "Payment verification failed."
                    };
                }
            }
        }
    }

