using Microsoft.EntityFrameworkCore;
using RentalManagementApp.Data;
using RentalManagementApp.Entities;
using RentalManagementApp.Services.Contracts;

namespace RentalManagementApp.Services
{
    public class TenantService : ITenantService
    {
        private readonly RentalManagementDbContext _context;

        public TenantService(RentalManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tenant>> GetAllTenantsAsync()
        {
            return await _context.Tenants
                .Include(t => t.Leases)
                .OrderBy(t => t.LastName)
                .ThenBy(t => t.FirstName)
                .ToListAsync();
        }

        public async Task<Tenant?> GetTenantByIdAsync(int id)
        {
            return await _context.Tenants
                .Include(t => t.Leases)
                .Include(t => t.Payments)
                .Include(t => t.MaintenanceRequests)
                .Include(t => t.Messages)
                .Include(t => t.Documents)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<Tenant> CreateTenantAsync(Tenant tenant)
        {
            tenant.CreatedDate = DateTime.Now;
            tenant.LastUpdated = DateTime.Now;
            
            _context.Tenants.Add(tenant);
            await _context.SaveChangesAsync();
            
            return tenant;
        }

        public async Task<Tenant> UpdateTenantAsync(Tenant tenant)
        {
            tenant.LastUpdated = DateTime.Now;
            
            _context.Tenants.Update(tenant);
            await _context.SaveChangesAsync();
            
            return tenant;
        }

        public async Task<bool> DeleteTenantAsync(int id)
        {
            var tenant = await _context.Tenants.FindAsync(id);
            if (tenant == null)
                return false;

            _context.Tenants.Remove(tenant);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<IEnumerable<Tenant>> GetTenantsByStatusAsync(string status)
        {
            return await _context.Tenants
                .Include(t => t.Leases)
                .Where(t => t.Status == status)
                .OrderBy(t => t.LastName)
                .ThenBy(t => t.FirstName)
                .ToListAsync();
        }

        public async Task<IEnumerable<Tenant>> GetTenantsByPropertyAsync(int propertyId)
        {
            return await _context.Tenants
                .Include(t => t.Leases)
                .Where(t => t.Leases.Any(l => l.Unit.PropertyId == propertyId))
                .OrderBy(t => t.LastName)
                .ThenBy(t => t.FirstName)
                .ToListAsync();
        }

        public async Task<int> GetTotalTenantsCountAsync()
        {
            return await _context.Tenants.CountAsync();
        }

        public async Task<int> GetActiveTenantsCountAsync()
        {
            return await _context.Tenants.CountAsync(t => t.Status == "active");
        }

        public async Task<int> GetTenantsWithNoticeCountAsync()
        {
            return await _context.Tenants.CountAsync(t => t.Status == "notice");
        }

        public async Task<int> GetTenantsWithOverduePaymentsCountAsync()
        {
            var overdueTenantIds = await _context.Payments
                .Where(p => p.Status == "overdue" && p.DueDate < DateTime.Now)
                .Select(p => p.TenantId)
                .Distinct()
                .ToListAsync();

            return overdueTenantIds.Count;
        }
    }
}
