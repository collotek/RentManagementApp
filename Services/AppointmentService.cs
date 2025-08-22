using Microsoft.EntityFrameworkCore;
using RentalManagementApp.Data;
using RentalManagementApp.Entities;
using RentalManagementApp.Services.Contracts;

namespace RentalManagementApp.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly RentalManagementDbContext _context;

        public AppointmentService(RentalManagementDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Appointment>> GetAllAppointmentsAsync()
        {
            return await _context.Appointments
                .Include(a => a.Property)
                .Include(a => a.Unit)
                .Include(a => a.Tenant)
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<Appointment?> GetAppointmentByIdAsync(int id)
        {
            return await _context.Appointments
                .Include(a => a.Property)
                .Include(a => a.Unit)
                .Include(a => a.Tenant)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Appointment> CreateAppointmentAsync(Appointment appointment)
        {
            appointment.CreatedDate = DateTime.Now;
            appointment.LastUpdated = DateTime.Now;
            
            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();
            
            return appointment;
        }

        public async Task<Appointment> UpdateAppointmentAsync(Appointment appointment)
        {
            appointment.LastUpdated = DateTime.Now;
            
            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync();
            
            return appointment;
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment == null)
                return false;

            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
            
            return true;
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByDateAsync(DateTime date)
        {
            return await _context.Appointments
                .Include(a => a.Property)
                .Include(a => a.Unit)
                .Include(a => a.Tenant)
                .Where(a => a.AppointmentDate.Date == date.Date)
                .OrderBy(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByTypeAsync(string type)
        {
            return await _context.Appointments
                .Include(a => a.Property)
                .Include(a => a.Unit)
                .Include(a => a.Tenant)
                .Where(a => a.Type == type)
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByPropertyAsync(int propertyId)
        {
            return await _context.Appointments
                .Include(a => a.Unit)
                .Include(a => a.Tenant)
                .Where(a => a.PropertyId == propertyId)
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<Appointment>> GetUpcomingAppointmentsAsync()
        {
            return await _context.Appointments
                .Include(a => a.Property)
                .Include(a => a.Unit)
                .Include(a => a.Tenant)
                .Where(a => a.AppointmentDate >= DateTime.Now.Date)
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.StartTime)
                .ToListAsync();
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByTenantAsync(int tenantId)
        {
            return await _context.Appointments
                .Include(a => a.Property)
                .Include(a => a.Unit)
                .Where(a => a.TenantId == tenantId)
                .OrderBy(a => a.AppointmentDate)
                .ThenBy(a => a.StartTime)
                .ToListAsync();
        }
    }
}
