using RentalManagementApp.Entities;

namespace RentalManagementApp.Services.Contracts
{
    public interface IMessageService
    {
        Task<IEnumerable<Message>> GetAllMessagesAsync();
        Task<Message?> GetMessageByIdAsync(int id);
        Task<Message> CreateMessageAsync(Message message);
        Task<Message> UpdateMessageAsync(Message message);
        Task<bool> DeleteMessageAsync(int id);
        Task<IEnumerable<Message>> GetConversationAsync(int tenantId1, int tenantId2);
        Task<IEnumerable<Message>> GetMessagesByTenantAsync(int tenantId);
        Task<IEnumerable<Message>> GetUnreadMessagesAsync(int tenantId);
        Task<bool> MarkMessageAsReadAsync(int messageId);
        Task<int> GetUnreadMessageCountAsync(int tenantId);
    }
}
