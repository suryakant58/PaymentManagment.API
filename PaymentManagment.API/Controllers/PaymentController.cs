using Microsoft.AspNetCore.Mvc;
using PaymentManagement.Application.Interfaces;
using PaymentManagment.Domain.DTOs;
//using PaymentManagment.API.DTOs;

namespace PaymentManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // -------------------------
        // Initiate Payment
        // -------------------------
        [HttpPost("initiate")]
        public async Task<IActionResult> InitiatePayment([FromBody] PaymentRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _paymentService.InitiatePaymentAsync(request);
            return Ok(response);
        }

        // -------------------------
        // Verify Payment
        // -------------------------
        [HttpGet("verify/{paymentId}")]
        public async Task<IActionResult> VerifyPayment(Guid paymentId)
        {
            var response = await _paymentService.VerifyPaymentAsync(paymentId);
            return Ok(response);
        }

        // -------------------------
        // Process Refund
        // -------------------------
        [HttpPost("refund")]
        public async Task<IActionResult> ProcessRefund([FromBody] RefundRequestDto request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var response = await _paymentService.ProcessRefundAsync(request);
            return Ok(response);
        }

        // -------------------------
        // Get Payment Details
        // -------------------------
        [HttpGet("{paymentId}")]
        public async Task<IActionResult> GetPaymentDetails(Guid paymentId)
        {
            var response = await _paymentService.GetPaymentDetailsAsync(paymentId);
            if (response == null)
                return NotFound($"Payment with ID {paymentId} not found.");

            return Ok(response);
        }

        // -------------------------
        // Get Payments by User
        // -------------------------
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetPaymentsByUser(Guid userId)
        {
            var response = await _paymentService.GetPaymentsByUserAsync(userId);
            return Ok(response);
        }

        // -------------------------
        // Get Payments by Course
        // -------------------------
        [HttpGet("course/{courseId}")]
        public async Task<IActionResult> GetPaymentsByCourse(Guid courseId)
        {
            var response = await _paymentService.GetPaymentsByCourseAsync(courseId);
            return Ok(response);
        }

        // -------------------------
        // Generate Invoice
        // -------------------------
        [HttpPost("invoice/{paymentId}")]
        public async Task<IActionResult> GenerateInvoice(Guid paymentId, [FromBody] string details)
        {
            var response = await _paymentService.GenerateInvoiceAsync(paymentId, details);
            return Ok(response);
        }
    }
}