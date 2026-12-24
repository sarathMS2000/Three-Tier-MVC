using DoctorAppointmentMVC.Models;

namespace DoctorAppointmentMVC.Services
{
    public class AppointmentApiClient : IAppointmentApiClient
    {
        private readonly HttpClient _httpClient;

        public AppointmentApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<PagedAppointmentsViewModel> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            var result = await _httpClient.GetFromJsonAsync<PagedAppointmentsViewModel>(
                $"api/Appointments/GetAllAppointments?pageNumber={pageNumber}&pageSize={pageSize}");
            return result ?? new PagedAppointmentsViewModel();
        }

        public async Task<AppointmentViewModel?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/appointments/GetAppointmentById/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<AppointmentViewModel>();
        }

        public async Task<List<AppointmentViewModel>> GetByMobileAsync(string mobileNumber)
        {
            var response = await _httpClient.GetAsync($"api/appointments/GetAppointmentsByMobile/{mobileNumber}");
            if (!response.IsSuccessStatusCode) return new List<AppointmentViewModel>();
            return await response.Content.ReadFromJsonAsync<List<AppointmentViewModel>>() ?? new();
        }

        public async Task<(bool IsSuccess, string Message)> CreateAsync(AppointmentViewModel model)
        {
            var payload = new
            {
                model.Name,
                model.MobileNumber,
                model.AppointmentDate,
                model.Description
            };

            var response = await _httpClient.PostAsJsonAsync("api/appointments/CreateAppointment", payload);
            var body = await response.Content.ReadFromJsonAsync<ApiResponseMessage>();

            if (response.IsSuccessStatusCode)
                return (true, $"Booked! Reference: {body?.BookingReference}");

            return (false, body?.Message ?? "Failed to create appointment.");
        }

        public async Task<(bool IsSuccess, string Message)> UpdateAsync(int id, AppointmentViewModel model)
        {
            var payload = new
            {
                model.Name,
                model.MobileNumber,
                model.AppointmentDate,
                model.Description,
                model.Status
            };

            var response = await _httpClient.PutAsJsonAsync($"api/appointments/UpdateAppointment/{id}", payload);
            var body = await response.Content.ReadFromJsonAsync<ApiResponseMessage>();

            if (response.IsSuccessStatusCode)
                return (true, body?.Message ?? "Updated successfully.");

            return (false, body?.Message ?? "Failed to update appointment.");
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/appointments/DeleteAppointment/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
