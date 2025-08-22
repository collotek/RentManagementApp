using RentalManagementApp.Entities;

namespace RentalManagementApp.Services.Contracts
{
    public interface IPaymentService
    {
        Task<IEnumerable<Payment>> GetAllPaymentsAsync();
        Task<Payment?> GetPaymentByIdAsync(int id);
        Task<Payment> CreatePaymentAsync(Payment payment);
        Task<Payment> UpdatePaymentAsync(Payment payment);
        Task<bool> DeletePaymentAsync(int id);
        Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(string status);
        Task<IEnumerable<Payment>> GetPaymentsByTenantAsync(int tenantId);
        Task<IEnumerable<Payment>> GetPaymentsByUnitAsync(int unitId);
        Task<decimal> GetCollectedThisMonthAsync();
        Task<decimal> GetOutstandingAmountAsync();
        Task<decimal> GetCollectionRateAsync();
        Task<int> GetLatePaymentsCountAsync();
        Task<IEnumerable<Payment>> GetOverduePaymentsAsync();
    }
}
