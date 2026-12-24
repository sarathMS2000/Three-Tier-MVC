using System.Net.Http.Json;
using LoanApplicationMVC.ViewModels;

namespace LoanApplicationMVC.Services
{
    public class LoanApiClient : ILoanApiClient
    {
        private readonly HttpClient _httpClient;

        public LoanApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<(bool IsSuccess, string Message)> SubmitAsync(CreateLoanViewModel model)
        {
            var payload = new
            {
                model.ApplicantName,
                PanNumber = model.PanNumber.Trim().ToUpper(),
                model.MonthlyIncome,
                model.LoanAmount,
                model.TenureMonths
            };

            var response = await _httpClient.PostAsJsonAsync("api/Loans/SubmitApplicationAsync", payload);
            var body = await response.Content.ReadFromJsonAsync<SubmitLoanApiResponse>();

            if (response.IsSuccessStatusCode)
                return (true, $"Submitted! App No: {body?.ApplicationNo} | Monthly EMI: ₹{body?.MonthlyEmi:N2}");

            return (false, body?.Message ?? "Failed to submit loan application.");
        }

        public async Task<PagedLoansViewModel> GetAllAsync(int pageNumber = 1, int pageSize = 10, string? status = null)
        {
            var url = $"api/Loans/GetAllApplicationsAsync?pageNumber={pageNumber}&pageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(status))
                url += $"&status={Uri.EscapeDataString(status)}";

            var result = await _httpClient.GetFromJsonAsync<PagedLoansViewModel>(url);
            return result ?? new PagedLoansViewModel();
        }

        public async Task<LoanItemViewModel?> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/Loans/GetApplicationByIdAsync/{id}");
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<LoanItemViewModel>();
        }

        public async Task<(bool IsSuccess, string Message)> UpdateStatusAsync(int id, string status)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Loans/UpdateApplicationStatusAsync/{id}", new { Status = status });
            var body = await response.Content.ReadFromJsonAsync<SubmitLoanApiResponse>();

            if (response.IsSuccessStatusCode)
                return (true, body?.Message ?? $"Status updated to {status}.");

            return (false, body?.Message ?? "Failed to update status.");
        }

        public async Task<(bool IsSuccess, string Message)> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/Loans/DeleteApplicationAsync/{id}");
            var body = await response.Content.ReadFromJsonAsync<SubmitLoanApiResponse>();

            if (response.IsSuccessStatusCode)
                return (true, body?.Message ?? "Application deleted.");

            return (false, body?.Message ?? "Failed to delete application.");
        }

        public async Task<List<LoanItemViewModel>> GetByPanAsync(string panNumber)
        {
            var response = await _httpClient.GetAsync($"api/Loans/GetApplicationsByPanAsync/{panNumber.Trim().ToUpper()}");
            if (!response.IsSuccessStatusCode) return new List<LoanItemViewModel>();
            return await response.Content.ReadFromJsonAsync<List<LoanItemViewModel>>() ?? new();
        }
    }
}
