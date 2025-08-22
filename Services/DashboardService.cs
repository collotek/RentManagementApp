using Microsoft.EntityFrameworkCore;
using RentalManagementApp.Data;
using RentalManagementApp.Models;

namespace RentalManagementApp.Services
{
    public class DashboardService
    {
        private readonly RentalManagementDbContext _context;

        public DashboardService(RentalManagementDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardModel> GetDashboardDataAsync()
        {
            var model = new DashboardModel
            {
                TotalProperties = await _context.Properties.CountAsync(),
                TotalTenants = await _context.Tenants.CountAsync(),
                TotalPayments = await _context.Payments.CountAsync(),
                TotalMaintenanceRequests = await _context.MaintenanceRequests.CountAsync()
            };

            // Payments per month for the last 12 months
            var last12Months = Enumerable.Range(0, 12)
                                         .Select(i => DateTime.Now.AddMonths(-i))
                                         .Reverse()
                                         .ToList();

            // Group payments by Year and Month, only considering payments with a PaidDate
            var payments = await _context.Payments
                .Where(p => p.PaidDate.HasValue)
                .ToListAsync();

            var groupedPayments = payments
                .GroupBy(p => new { Year = p.PaidDate.Value.Year, Month = p.PaidDate.Value.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalAmount = g.Sum(p => p.Amount)
                })
                .ToList();

            foreach (var month in last12Months)
            {
                var monthData = groupedPayments
                    .FirstOrDefault(g => g.Year == month.Year && g.Month == month.Month);

                model.PaymentsOverTime.Add(new MonthlyPaymentModel
                {
                    Month = month.ToString("MMM yyyy"),
                    TotalAmount = monthData?.TotalAmount ?? 0
                });
            }

            return model;
        }

    }
}

