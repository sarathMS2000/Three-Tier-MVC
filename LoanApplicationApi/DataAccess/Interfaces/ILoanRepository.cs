using DataAccess.Entities;

namespace DataAccess.Interfaces
{
    public interface ILoanRepository
    {
        Task<LoanApplication> AddAsync(LoanApplication loan);
        Task<(IEnumerable<LoanApplication> Items, int TotalCount)> GetAllPagedAsync(int pageNumber, int pageSize, string? status);
        Task<LoanApplication?> GetByIdAsync(int id);
        Task UpdateAsync(LoanApplication loan);
        Task DeleteAsync(LoanApplication loan);
        Task<IEnumerable<LoanApplication>> GetByPanNumberAsync(string panNumber);
        Task<int> GetActiveLoansCountByPanAsync(string panNumber);
        Task<bool> ApplicationNoExistsAsync(string applicationNo);
    }
}
