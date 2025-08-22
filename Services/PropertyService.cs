using Microsoft.EntityFrameworkCore;
using RentalManagementApp.Data;
using RentalManagementApp.Entities;
using RentalManagementApp.Services.Contracts;

namespace RentalManagementApp.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly RentalManagementDbContext _context;

        public PropertyService(RentalManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Property>> GetAllPropertiesAsync()
        {
            return await _context.Properties
                .Include(p => p.Units)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Property?> GetPropertyByIdAsync(int id)
        {
            return await _context.Properties
                .Include(p => p.Units)
                .Include(p => p.MaintenanceRequests)
                .Include(p => p.Documents)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Property> CreatePropertyAsync(Property property)
        {
            property.CreatedDate = DateTime.Now;
            property.LastUpdated = DateTime.Now;
            
            _context.Properties.Add(property);
            await _context.SaveChangesAsync();
            
            return property;
        }

        public async Task<Property> UpdatePropertyAsync(Property property)
        {
            property.LastUpdated = DateTime.Now;
            
            _context.Properties.Update(property);
            await _context.SaveChangesAsync();
            
            return property;
        }

        public async Task<bool> DeletePropertyAsync(int id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null)
                return false;

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<IEnumerable<Property>> GetPropertiesByStatusAsync(string status)
        {
            return await _context.Properties
                .Include(p => p.Units)
                .Where(p => p.Status == status)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<int> GetTotalPropertiesCountAsync()
        {
            return await _context.Properties.CountAsync();
        }

        public async Task<decimal> GetTotalPortfolioValueAsync()
        {
            return await _context.Properties.SumAsync(p => p.EstimatedValue);
        }

        public async Task<int> GetTotalOccupiedUnitsAsync()
        {
            return await _context.Units.CountAsync(u => u.Status == "occupied");
        }

        public async Task<int> GetTotalUnitsCountAsync()
        {
            return await _context.Units.CountAsync();
        }
    }
}
