using BusinessLogic.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Interfaces
{
    public interface IAppointmentService
    {
        Task<string> CreateAppointmentAsync(CreateAppointmentDto dto);
        Task<PagedResponseDto<AppointmentResponseDto>> GetAllAppointmentsAsync(int pageNumber, int pageSize);
        Task<AppointmentResponseDto?> GetAppointmentByIdAsync(int id);
        Task<bool> UpdateAppointmentAsync(int id, UpdateAppointmentDto dto);
        Task<bool> DeleteAppointmentAsync(int id);
        Task<IEnumerable<AppointmentResponseDto>> GetAppointmentsByMobileAsync(string mobileNumber);
    }
}