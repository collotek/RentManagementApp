using RentalManagementApp.Entities;

namespace RentalManagementApp.Services.Contracts
{
    public interface IPropertyService
    {
        Task<IEnumerable<Property>> GetAllPropertiesAsync();
        Task<Property?> GetPropertyByIdAsync(int id);
        Task<Property> CreatePropertyAsync(Property property);
        Task<Property> UpdatePropertyAsync(Property property);
        Task<bool> DeletePropertyAsync(int id);
        Task<IEnumerable<Property>> GetPropertiesByStatusAsync(string status);
        Task<int> GetTotalPropertiesCountAsync();
        Task<decimal> GetTotalPortfolioValueAsync();
        Task<int> GetTotalOccupiedUnitsAsync();
        Task<int> GetTotalUnitsCountAsync();
    }
}
