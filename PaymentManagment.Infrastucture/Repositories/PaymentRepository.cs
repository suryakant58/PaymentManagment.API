namespace PaymentManagment.Infrastucture.Providers
{
    using Microsoft.EntityFrameworkCore;
    using PaymentManagment.Domain.Entities;
    using PaymentManagment.Infrastucture.Data;
    using PaymentManagment.Infrastucture.Repositories.Interfaces;

    namespace PaymentManagement.Infrastructure.Repositories
    {
        public class PaymentRepository : IPaymentRepository
        {
            private readonly PaymentDbContext _context;

            public PaymentRepository(PaymentDbContext context)
            {
                _context = context;
            }

            public async Task<Payment> AddPaymentAsync(Payment payment)
            {
                _context.Payments.Add(payment);
                await _context.SaveChangesAsync();
                return payment;
            }

            public async Task<Payment?> GetPaymentByIdAsync(Guid id)
            {
                return await _context.Payments
                    .Include(p => p.Invoice)
                    .Include(p => p.Refunds)
                    .FirstOrDefaultAsync(p => p.PaymentId == id);
            }

            public async Task<IEnumerable<Payment>> GetPaymentsByUserAsync(Guid userId)
            {
                return await _context.Payments
                    .Where(p => p.UserId == userId)
                    .Include(p => p.Invoice)
                    .Include(p => p.Refunds)
                    .ToListAsync();
            }

            public async Task<IEnumerable<Payment>> GetPaymentsByCourseAsync(Guid courseId)
            {
                return await _context.Payments
                    .Where(p => p.CourseId == courseId)
                    .Include(p => p.Invoice)
                    .Include(p => p.Refunds)
                    .ToListAsync();
            }

            public async Task UpdatePaymentAsync(Payment payment)
            {
                _context.Payments.Update(payment);
                await _context.SaveChangesAsync();
            }

            public async Task<Invoice> AddInvoiceAsync(Invoice invoice)
            {
                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync();
                return invoice;
            }

            public async Task<Refund> AddRefundAsync(Refund refund)
            {
                _context.Refunds.Add(refund);
                await _context.SaveChangesAsync();
                return refund;
            }
        }
    }
}
