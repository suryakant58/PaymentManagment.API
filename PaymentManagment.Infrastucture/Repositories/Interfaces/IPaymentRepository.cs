using PaymentManagment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentManagment.Infrastucture.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task<Payment> AddPaymentAsync(Payment payment);
        Task<Payment?> GetPaymentByIdAsync(Guid id);
        Task<IEnumerable<Payment>> GetPaymentsByUserAsync(Guid userId);
        Task<IEnumerable<Payment>> GetPaymentsByCourseAsync(Guid courseId);
        Task UpdatePaymentAsync(Payment payment);

        Task<Invoice> AddInvoiceAsync(Invoice invoice);
        Task<Refund> AddRefundAsync(Refund refund);
    }

}
