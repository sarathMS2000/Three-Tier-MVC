using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Interfaces
{
    public interface IAppointmentRepository
    {
        Task<Appointment> AddAsync(Appointment appointment);
        Task<(IEnumerable<Appointment> Items, int TotalCount)> GetAllPagedAsync(int pageNumber, int pageSize);
        Task<Appointment?> GetByIdAsync(int id);
        Task UpdateAsync(Appointment appointment);
        Task DeleteAsync(Appointment appointment);
        Task<IEnumerable<Appointment>> GetByMobileNumberAsync(string mobileNumber);
        Task<int> GetDailyAppointmentCountAsync(DateTime date);
        Task<int> GetDailyMobileAppointmentCountAsync(string mobileNumber, DateTime date);
        Task<bool> BookingReferenceExistsAsync(string bookingReference);
    }
}
