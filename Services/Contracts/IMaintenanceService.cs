using RentalManagementApp.Entities;

namespace RentalManagementApp.Services.Contracts
{
    public interface IMaintenanceService
    {
        Task<IEnumerable<MaintenanceRequest>> GetAllMaintenanceRequestsAsync();
        Task<MaintenanceRequest?> GetMaintenanceRequestByIdAsync(int id);
        Task<MaintenanceRequest> CreateMaintenanceRequestAsync(MaintenanceRequest request);
        Task<MaintenanceRequest> UpdateMaintenanceRequestAsync(MaintenanceRequest request);
        Task<bool> DeleteMaintenanceRequestAsync(int id);
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByStatusAsync(string status);
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByPriorityAsync(string priority);
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByTenantAsync(int tenantId);
        Task<IEnumerable<MaintenanceRequest>> GetRequestsByPropertyAsync(int propertyId);
        Task<int> GetOpenRequestsCountAsync();
        Task<int> GetInProgressRequestsCountAsync();
        Task<int> GetCompletedRequestsCountAsync();
        Task<decimal> GetTotalCostAsync();
        Task<IEnumerable<MaintenanceRequest>> GetUrgentRequestsAsync();
    }
}
