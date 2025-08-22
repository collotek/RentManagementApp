using Microsoft.EntityFrameworkCore;
using RentalManagementApp.Data;
using RentalManagementApp.Entities;
using RentalManagementApp.Services.Contracts;

namespace RentalManagementApp.Services
{
    public class NotificationService : INotificationService
    {
        private readonly RentalManagementDbContext _context;

        public NotificationService(RentalManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Notification>> GetAllNotificationsAsync()
        {
            return await _context.Notifications
                .Include(n => n.Property)
                .Include(n => n.Unit)
                .Include(n => n.Tenant)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }

        public async Task<Notification?> GetNotificationByIdAsync(int id)
        {
            return await _context.Notifications
                .Include(n => n.Property)
                .Include(n => n.Unit)
                .Include(n => n.Tenant)
                .FirstOrDefaultAsync(n => n.Id == id);
        }

        public async Task<Notification> CreateNotificationAsync(Notification notification)
        {
            notification.CreatedDate = DateTime.Now;
            
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            
            return notification;
        }

        public async Task<Notification> UpdateNotificationAsync(Notification notification)
        {
            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync();
            
            return notification;
        }

        public async Task<bool> DeleteNotificationAsync(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
                return false;

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<IEnumerable<Notification>> GetNotificationsByTypeAsync(string type)
        {
            return await _context.Notifications
                .Include(n => n.Property)
                .Include(n => n.Unit)
                .Include(n => n.Tenant)
                .Where(n => n.Type == type)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetNotificationsByPriorityAsync(string priority)
        {
            return await _context.Notifications
                .Include(n => n.Property)
                .Include(n => n.Unit)
                .Include(n => n.Tenant)
                .Where(n => n.Priority == priority)
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Notification>> GetUnreadNotificationsAsync()
        {
            return await _context.Notifications
                .Include(n => n.Property)
                .Include(n => n.Unit)
                .Include(n => n.Tenant)
                .Where(n => n.Status == "unread")
                .OrderByDescending(n => n.CreatedDate)
                .ToListAsync();
        }

        public async Task<bool> MarkNotificationAsReadAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification == null)
                return false;

            notification.Status = "read";
            notification.ReadDate = DateTime.Now;
            
            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<bool> MarkAllNotificationsAsReadAsync()
        {
            var unreadNotifications = await _context.Notifications
                .Where(n => n.Status == "unread")
                .ToListAsync();

            foreach (var notification in unreadNotifications)
            {
                notification.Status = "read";
                notification.ReadDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetUnreadNotificationCountAsync()
        {
            return await _context.Notifications
                .CountAsync(n => n.Status == "unread");
        }

        public async Task<int> GetHighPriorityNotificationCountAsync()
        {
            return await _context.Notifications
                .CountAsync(n => n.Priority == "high" || n.Priority == "urgent");
        }

        public async Task<int> GetTodayNotificationCountAsync()
        {
            var today = DateTime.Now.Date;
            return await _context.Notifications
                .CountAsync(n => n.CreatedDate.Date == today);
        }

        public async Task<int> GetTotalNotificationCountAsync()
        {
            return await _context.Notifications.CountAsync();
        }
    }
}
