using Microsoft.EntityFrameworkCore;
using RentalManagementApp.Data;
using RentalManagementApp.Entities;
using RentalManagementApp.Services.Contracts;

namespace RentalManagementApp.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly RentalManagementDbContext _context;

        public DocumentService(RentalManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Document>> GetAllDocumentsAsync()
        {
            return await _context.Documents
                .Include(d => d.Property)
                .Include(d => d.Unit)
                .Include(d => d.Tenant)
                .OrderByDescending(d => d.CreatedDate)
                .ToListAsync();
        }

        public async Task<Document?> GetDocumentByIdAsync(int id)
        {
            return await _context.Documents
                .Include(d => d.Property)
                .Include(d => d.Unit)
                .Include(d => d.Tenant)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<Document> CreateDocumentAsync(Document document)
        {
            document.CreatedDate = DateTime.Now;
            document.LastUpdated = DateTime.Now;
            
            _context.Documents.Add(document);
            await _context.SaveChangesAsync();
            
            return document;
        }

        public async Task<Document> UpdateDocumentAsync(Document document)
        {
            document.LastUpdated = DateTime.Now;
            
            _context.Documents.Update(document);
            await _context.SaveChangesAsync();
            
            return document;
        }

        public async Task<bool> DeleteDocumentAsync(int id)
        {
            var document = await _context.Documents.FindAsync(id);
            if (document == null)
                return false;

            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<IEnumerable<Document>> GetDocumentsByTypeAsync(string type)
        {
            return await _context.Documents
                .Include(d => d.Property)
                .Include(d => d.Unit)
                .Include(d => d.Tenant)
                .Where(d => d.Type == type)
                .OrderByDescending(d => d.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetDocumentsByStatusAsync(string status)
        {
            return await _context.Documents
                .Include(d => d.Property)
                .Include(d => d.Unit)
                .Include(d => d.Tenant)
                .Where(d => d.Status == status)
                .OrderByDescending(d => d.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetDocumentsByPropertyAsync(int propertyId)
        {
            return await _context.Documents
                .Include(d => d.Unit)
                .Include(d => d.Tenant)
                .Where(d => d.PropertyId == propertyId)
                .OrderByDescending(d => d.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Document>> GetDocumentsByTenantAsync(int tenantId)
        {
            return await _context.Documents
                .Include(d => d.Property)
                .Include(d => d.Unit)
                .Where(d => d.TenantId == tenantId)
                .OrderByDescending(d => d.CreatedDate)
                .ToListAsync();
        }

        public async Task<int> GetTotalDocumentsCountAsync()
        {
            return await _context.Documents.CountAsync();
        }

        public async Task<int> GetActiveLeasesCountAsync()
        {
            return await _context.Documents
                .CountAsync(d => d.Type == "Lease" && d.Status == "active");
        }

        public async Task<int> GetExpiringSoonCountAsync()
        {
            var thirtyDaysFromNow = DateTime.Now.AddDays(30);
            return await _context.Documents
                .CountAsync(d => d.ExpirationDate.HasValue && 
                               d.ExpirationDate <= thirtyDaysFromNow &&
                               d.Status == "active");
        }

        public async Task<long> GetStorageUsedAsync()
        {
            return await _context.Documents.SumAsync(d => d.FileSize);
        }

        public async Task<IEnumerable<Document>> GetExpiringDocumentsAsync(int daysAhead)
        {
            var targetDate = DateTime.Now.AddDays(daysAhead);
            return await _context.Documents
                .Include(d => d.Property)
                .Include(d => d.Unit)
                .Include(d => d.Tenant)
                .Where(d => d.ExpirationDate.HasValue && 
                           d.ExpirationDate <= targetDate &&
                           d.Status == "active")
                .OrderBy(d => d.ExpirationDate)
                .ToListAsync();
        }
    }
}
