using Microsoft.EntityFrameworkCore;
using RentalManagementApp.Data;
using RentalManagementApp.Entities;
using RentalManagementApp.Services.Contracts;

namespace RentalManagementApp.Services
{
    public class MaintenanceService : IMaintenanceService
    {
        private readonly RentalManagementDbContext _context;

        public MaintenanceService(RentalManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetAllMaintenanceRequestsAsync()
        {
            return await _context.MaintenanceRequests
                .Include(m => m.Unit)
                .Include(m => m.Tenant)
                .Include(m => m.Contractor)
                .OrderByDescending(m => m.RequestDate)
                .ToListAsync();
        }

        public async Task<MaintenanceRequest?> GetMaintenanceRequestByIdAsync(int id)
        {
            return await _context.MaintenanceRequests
                .Include(m => m.Unit)
                .Include(m => m.Tenant)
                .Include(m => m.Contractor)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<MaintenanceRequest> CreateMaintenanceRequestAsync(MaintenanceRequest request)
        {
            request.CreatedDate = DateTime.Now;
            request.LastUpdated = DateTime.Now;
            request.RequestDate = DateTime.Now;
            
            _context.MaintenanceRequests.Add(request);
            await _context.SaveChangesAsync();
            
            return request;
        }

        public async Task<MaintenanceRequest> UpdateMaintenanceRequestAsync(MaintenanceRequest request)
        {
            request.LastUpdated = DateTime.Now;
            
            _context.MaintenanceRequests.Update(request);
            await _context.SaveChangesAsync();
            
            return request;
        }

        public async Task<bool> DeleteMaintenanceRequestAsync(int id)
        {
            var request = await _context.MaintenanceRequests.FindAsync(id);
            if (request == null)
                return false;

            _context.MaintenanceRequests.Remove(request);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByStatusAsync(string status)
        {
            return await _context.MaintenanceRequests
                .Include(m => m.Unit)
                .Include(m => m.Tenant)
                .Include(m => m.Contractor)
                .Where(m => m.Status == status)
                .OrderByDescending(m => m.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByPriorityAsync(string priority)
        {
            return await _context.MaintenanceRequests
                .Include(m => m.Unit)
                .Include(m => m.Tenant)
                .Include(m => m.Contractor)
                .Where(m => m.Priority == priority)
                .OrderByDescending(m => m.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByTenantAsync(int tenantId)
        {
            return await _context.MaintenanceRequests
                .Include(m => m.Unit)
                .Include(m => m.Contractor)
                .Where(m => m.TenantId == tenantId)
                .OrderByDescending(m => m.RequestDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetRequestsByPropertyAsync(int propertyId)
        {
            return await _context.MaintenanceRequests
                .Include(m => m.Unit)
                .Include(m => m.Tenant)
                .Include(m => m.Contractor)
                .Where(m => m.Unit.PropertyId == propertyId)
                .OrderByDescending(m => m.RequestDate)
                .ToListAsync();
        }

        public async Task<int> GetOpenRequestsCountAsync()
        {
            return await _context.MaintenanceRequests
                .CountAsync(m => m.Status == "pending" || m.Status == "assigned");
        }

        public async Task<int> GetInProgressRequestsCountAsync()
        {
            return await _context.MaintenanceRequests
                .CountAsync(m => m.Status == "in_progress");
        }

        public async Task<int> GetCompletedRequestsCountAsync()
        {
            return await _context.MaintenanceRequests
                .CountAsync(m => m.Status == "completed");
        }

        public async Task<decimal> GetTotalCostAsync()
        {
            return await _context.MaintenanceRequests
                .Where(m => m.ActualCost.HasValue)
                .SumAsync(m => m.ActualCost.Value);
        }

        public async Task<IEnumerable<MaintenanceRequest>> GetUrgentRequestsAsync()
        {
            return await _context.MaintenanceRequests
                .Include(m => m.Unit)
                .Include(m => m.Tenant)
                .Include(m => m.Contractor)
                .Where(m => m.Priority == "urgent" && 
                           (m.Status == "pending" || m.Status == "assigned"))
                .OrderBy(m => m.RequestDate)
                .ToListAsync();
        }
    }
}
