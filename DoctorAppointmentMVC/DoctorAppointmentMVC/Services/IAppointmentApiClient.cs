using DoctorAppointmentMVC.Models;
namespace DoctorAppointmentMVC.Services
{
    public interface IAppointmentApiClient
    {
        Task<PagedAppointmentsViewModel> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<AppointmentViewModel?> GetByIdAsync(int id);
        Task<List<AppointmentViewModel>> GetByMobileAsync(string mobileNumber);
        Task<(bool IsSuccess, string Message)> CreateAsync(AppointmentViewModel model);
        Task<(bool IsSuccess, string Message)> UpdateAsync(int id, AppointmentViewModel model);
        Task<bool> DeleteAsync(int id);
    }
}
