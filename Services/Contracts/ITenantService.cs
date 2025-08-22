using RentalManagementApp.Entities;

namespace RentalManagementApp.Services.Contracts
{
    public interface ITenantService
    {
        Task<IEnumerable<Tenant>> GetAllTenantsAsync();
        Task<Tenant?> GetTenantByIdAsync(int id);
        Task<Tenant> CreateTenantAsync(Tenant tenant);
        Task<Tenant> UpdateTenantAsync(Tenant tenant);
        Task<bool> DeleteTenantAsync(int id);
        Task<IEnumerable<Tenant>> GetTenantsByStatusAsync(string status);
        Task<IEnumerable<Tenant>> GetTenantsByPropertyAsync(int propertyId);
        Task<int> GetTotalTenantsCountAsync();
        Task<int> GetActiveTenantsCountAsync();
        Task<int> GetTenantsWithNoticeCountAsync();
        Task<int> GetTenantsWithOverduePaymentsCountAsync();
    }
}
