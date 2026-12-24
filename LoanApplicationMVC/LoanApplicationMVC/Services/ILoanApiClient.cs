using LoanApplicationMVC.ViewModels;

namespace LoanApplicationMVC.Services
{
    public interface ILoanApiClient
    {
        Task<(bool IsSuccess, string Message)> SubmitAsync(CreateLoanViewModel model);
        Task<PagedLoansViewModel> GetAllAsync(int pageNumber = 1, int pageSize = 10, string? status = null);
        Task<LoanItemViewModel?> GetByIdAsync(int id);
        Task<(bool IsSuccess, string Message)> UpdateStatusAsync(int id, string status);
        Task<(bool IsSuccess, string Message)> DeleteAsync(int id);
        Task<List<LoanItemViewModel>> GetByPanAsync(string panNumber);
    }
}
