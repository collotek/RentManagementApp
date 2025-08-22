using Microsoft.EntityFrameworkCore;
using RentalManagementApp.Data;
using RentalManagementApp.Entities;
using RentalManagementApp.Services.Contracts;

namespace RentalManagementApp.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly RentalManagementDbContext _context;

        public PaymentService(RentalManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Payment>> GetAllPaymentsAsync()
        {
            return await _context.Payments
                .Include(p => p.Unit)
                .Include(p => p.Tenant)
                .Include(p => p.Lease)
                .OrderByDescending(p => p.DueDate)
                .ToListAsync();
        }

        public async Task<Payment?> GetPaymentByIdAsync(int id)
        {
            return await _context.Payments
                .Include(p => p.Unit)
                .Include(p => p.Tenant)
                .Include(p => p.Lease)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Payment> CreatePaymentAsync(Payment payment)
        {
            payment.CreatedDate = DateTime.Now;
            payment.LastUpdated = DateTime.Now;
            
            // Calculate days late if overdue
            if (payment.Status == "overdue" && payment.DueDate < DateTime.Now)
            {
                payment.DaysLate = (int)(DateTime.Now - payment.DueDate).TotalDays;
            }
            
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            
            return payment;
        }

        public async Task<Payment> UpdatePaymentAsync(Payment payment)
        {
            payment.LastUpdated = DateTime.Now;
            
            // Recalculate days late if overdue
            if (payment.Status == "overdue" && payment.DueDate < DateTime.Now)
            {
                payment.DaysLate = (int)(DateTime.Now - payment.DueDate).TotalDays;
            }
            
            _context.Payments.Update(payment);
            await _context.SaveChangesAsync();
            
            return payment;
        }

        public async Task<bool> DeletePaymentAsync(int id)
        {
            var payment = await _context.Payments.FindAsync(id);
            if (payment == null)
                return false;

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(string status)
        {
            return await _context.Payments
                .Include(p => p.Unit)
                .Include(p => p.Tenant)
                .Where(p => p.Status == status)
                .OrderByDescending(p => p.DueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByTenantAsync(int tenantId)
        {
            return await _context.Payments
                .Include(p => p.Unit)
                .Include(p => p.Lease)
                .Where(p => p.TenantId == tenantId)
                .OrderByDescending(p => p.DueDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByUnitAsync(int unitId)
        {
            return await _context.Payments
                .Include(p => p.Tenant)
                .Include(p => p.Lease)
                .Where(p => p.UnitId == unitId)
                .OrderByDescending(p => p.DueDate)
                .ToListAsync();
        }

        public async Task<decimal> GetCollectedThisMonthAsync()
        {
            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
            
            return await _context.Payments
                .Where(p => p.Status == "paid" && 
                           p.PaidDate >= startOfMonth && 
                           p.PaidDate <= endOfMonth)
                .SumAsync(p => p.Amount);
        }

        public async Task<decimal> GetOutstandingAmountAsync()
        {
            return await _context.Payments
                .Where(p => p.Status == "pending" || p.Status == "overdue")
                .SumAsync(p => p.Amount);
        }

        public async Task<decimal> GetCollectionRateAsync()
        {
            var totalDue = await _context.Payments
                .Where(p => p.DueDate <= DateTime.Now)
                .SumAsync(p => p.Amount);
                
            var totalCollected = await _context.Payments
                .Where(p => p.Status == "paid" && p.DueDate <= DateTime.Now)
                .SumAsync(p => p.Amount);
                
            return totalDue > 0 ? (totalCollected / totalDue) * 100 : 0;
        }

        public async Task<int> GetLatePaymentsCountAsync()
        {
            return await _context.Payments
                .CountAsync(p => p.Status == "overdue" || p.Status == "late");
        }

        public async Task<IEnumerable<Payment>> GetOverduePaymentsAsync()
        {
            return await _context.Payments
                .Include(p => p.Unit)
                .Include(p => p.Tenant)
                .Where(p => p.Status == "overdue" && p.DueDate < DateTime.Now)
                .OrderBy(p => p.DueDate)
                .ToListAsync();
        }
    }
}
