using RentalManagementApp.Entities;

namespace RentalManagementApp.Services.Contracts
{
    public interface IDocumentService
    {
        Task<IEnumerable<Document>> GetAllDocumentsAsync();
        Task<Document?> GetDocumentByIdAsync(int id);
        Task<Document> CreateDocumentAsync(Document document);
        Task<Document> UpdateDocumentAsync(Document document);
        Task<bool> DeleteDocumentAsync(int id);
        Task<IEnumerable<Document>> GetDocumentsByTypeAsync(string type);
        Task<IEnumerable<Document>> GetDocumentsByStatusAsync(string status);
        Task<IEnumerable<Document>> GetDocumentsByPropertyAsync(int propertyId);
        Task<IEnumerable<Document>> GetDocumentsByTenantAsync(int tenantId);
        Task<int> GetTotalDocumentsCountAsync();
        Task<int> GetActiveLeasesCountAsync();
        Task<int> GetExpiringSoonCountAsync();
        Task<long> GetStorageUsedAsync();
        Task<IEnumerable<Document>> GetExpiringDocumentsAsync(int daysAhead);
    }
}
