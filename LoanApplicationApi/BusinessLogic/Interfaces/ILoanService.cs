using BusinessLogic.DTOs;

namespace BusinessLogic.Interfaces
{
    public interface ILoanService
    {
        Task<(string ApplicationNo, decimal EmiAmount)> SubmitApplicationAsync(CreateLoanDto dto);
        Task<PagedResponseDto<LoanResponseDto>> GetAllApplicationsAsync(int pageNumber, int pageSize, string? status);
        Task<LoanResponseDto?> GetApplicationByIdAsync(int id);
        Task<bool> UpdateApplicationStatusAsync(int id, UpdateLoanStatusDto dto);
        Task<bool> DeleteApplicationAsync(int id);
        Task<IEnumerable<LoanResponseDto>> GetApplicationsByPanAsync(string panNumber);
    }
}
