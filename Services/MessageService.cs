using Microsoft.EntityFrameworkCore;
using RentalManagementApp.Data;
using RentalManagementApp.Entities;
using RentalManagementApp.Services.Contracts;

namespace RentalManagementApp.Services
{
    public class MessageService : IMessageService
    {
        private readonly RentalManagementDbContext _context;

        public MessageService(RentalManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Message>> GetAllMessagesAsync()
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Recipient)
                .OrderByDescending(m => m.SentDate)
                .ToListAsync();
        }

        public async Task<Message?> GetMessageByIdAsync(int id)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Recipient)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Message> CreateMessageAsync(Message message)
        {
            message.CreatedDate = DateTime.Now;
            message.LastUpdated = DateTime.Now;
            message.SentDate = DateTime.Now;
            
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            
            return message;
        }

        public async Task<Message> UpdateMessageAsync(Message message)
        {
            message.LastUpdated = DateTime.Now;
            
            _context.Messages.Update(message);
            await _context.SaveChangesAsync();
            
            return message;
        }

        public async Task<bool> DeleteMessageAsync(int id)
        {
            var message = await _context.Messages.FindAsync(id);
            if (message == null)
                return false;

            _context.Messages.Remove(message);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<IEnumerable<Message>> GetConversationAsync(int tenantId1, int tenantId2)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Recipient)
                .Where(m => (m.SenderId == tenantId1 && m.RecipientId == tenantId2) ||
                           (m.SenderId == tenantId2 && m.RecipientId == tenantId1))
                .OrderBy(m => m.SentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Message>> GetMessagesByTenantAsync(int tenantId)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Recipient)
                .Where(m => m.SenderId == tenantId || m.RecipientId == tenantId)
                .OrderByDescending(m => m.SentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Message>> GetUnreadMessagesAsync(int tenantId)
        {
            return await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Recipient)
                .Where(m => m.RecipientId == tenantId && m.Status == "sent")
                .OrderByDescending(m => m.SentDate)
                .ToListAsync();
        }

        public async Task<bool> MarkMessageAsReadAsync(int messageId)
        {
            var message = await _context.Messages.FindAsync(messageId);
            if (message == null)
                return false;

            message.Status = "read";
            message.ReadDate = DateTime.Now;
            message.LastUpdated = DateTime.Now;
            
            _context.Messages.Update(message);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<int> GetUnreadMessageCountAsync(int tenantId)
        {
            return await _context.Messages
                .CountAsync(m => m.RecipientId == tenantId && m.Status == "sent");
        }
    }
}
