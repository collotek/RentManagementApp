using RentalManagementApp.Entities;

namespace RentalManagementApp.Services.Contracts
{
    public interface INotificationService
    {
        Task<IEnumerable<Notification>> GetAllNotificationsAsync();
        Task<Notification?> GetNotificationByIdAsync(int id);
        Task<Notification> CreateNotificationAsync(Notification notification);
        Task<Notification> UpdateNotificationAsync(Notification notification);
        Task<bool> DeleteNotificationAsync(int id);
        Task<IEnumerable<Notification>> GetNotificationsByTypeAsync(string type);
        Task<IEnumerable<Notification>> GetNotificationsByPriorityAsync(string priority);
        Task<IEnumerable<Notification>> GetUnreadNotificationsAsync();
        Task<bool> MarkNotificationAsReadAsync(int notificationId);
        Task<bool> MarkAllNotificationsAsReadAsync();
        Task<int> GetUnreadNotificationCountAsync();
        Task<int> GetHighPriorityNotificationCountAsync();
        Task<int> GetTodayNotificationCountAsync();
        Task<int> GetTotalNotificationCountAsync();
    }
}
