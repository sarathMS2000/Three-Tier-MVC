
using DataAccess.Data;
using DataAccess.Entities;
using DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace DataAccess.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly AppDbContext _context;

        public AppointmentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Appointment> AddAsync(Appointment appointment)
        {
            await _context.Appointments.AddAsync(appointment);
            await _context.SaveChangesAsync();
            return appointment;
        }

        public async Task<(IEnumerable<Appointment> Items, int TotalCount)> GetAllPagedAsync(int pageNumber, int pageSize)
        {
            var query = _context.Appointments.AsNoTracking();
            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(a => a.CreatedDate)
                .ThenByDescending(a => a.AppointmentId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Appointment?> GetByIdAsync(int id)
        {
            return await _context.Appointments.FindAsync(id);
        }

        public async Task UpdateAsync(Appointment appointment)
        {
            _context.Appointments.Update(appointment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Appointment appointment)
        {
            _context.Appointments.Remove(appointment);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Appointment>> GetByMobileNumberAsync(string mobileNumber)
        {
            return await _context.Appointments
                .AsNoTracking()
                .Where(a => a.MobileNumber == mobileNumber)
                .OrderByDescending(a => a.CreatedDate)
                .ThenByDescending(a => a.AppointmentId)
                .ToListAsync();
        }

        public async Task<int> GetDailyAppointmentCountAsync(DateTime date)
        {
            var startOfDay = date.Date;
            var endOfDay = startOfDay.AddDays(1);

            return await _context.Appointments
                .CountAsync(a => a.AppointmentDate >= startOfDay && a.AppointmentDate < endOfDay);
        }

        public async Task<int> GetDailyMobileAppointmentCountAsync(string mobileNumber, DateTime date)
        {
            var startOfDay = date.Date;
            var endOfDay = startOfDay.AddDays(1);

            return await _context.Appointments
                .CountAsync(a => a.MobileNumber == mobileNumber
                              && a.AppointmentDate >= startOfDay
                              && a.AppointmentDate < endOfDay);
        }

        public async Task<bool> BookingReferenceExistsAsync(string bookingReference)
        {
            return await _context.Appointments.AnyAsync(a => a.BookingReference == bookingReference);
        }
    }

}
