using DataAccess.Data;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class LoanRepository : ILoanRepository
    {
        private readonly AppDbContext _context;

        public LoanRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<LoanApplication> AddAsync(LoanApplication loan)
        {
            await _context.LoanApplications.AddAsync(loan);
            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task<(IEnumerable<LoanApplication> Items, int TotalCount)> GetAllPagedAsync(int pageNumber, int pageSize, string? status)
        {
            var query = _context.LoanApplications.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(status))
                query = query.Where(l => l.Status == status);

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(l => l.AppliedDate)
                .ThenByDescending(l => l.ApplicationId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<LoanApplication?> GetByIdAsync(int id)
        {
            return await _context.LoanApplications.FindAsync(id);
        }

        public async Task UpdateAsync(LoanApplication loan)
        {
            _context.LoanApplications.Update(loan);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(LoanApplication loan)
        {
            _context.LoanApplications.Remove(loan);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<LoanApplication>> GetByPanNumberAsync(string panNumber)
        {
            return await _context.LoanApplications
                .AsNoTracking()
                .Where(l => l.PanNumber == panNumber)
                .OrderByDescending(l => l.AppliedDate)
                .ThenByDescending(l => l.ApplicationId)
                .ToListAsync();
        }

        public async Task<int> GetActiveLoansCountByPanAsync(string panNumber)
        {
            return await _context.LoanApplications
                .CountAsync(l => l.PanNumber == panNumber && (l.Status == "Pending" || l.Status == "Approved"));
        }

        public async Task<bool> ApplicationNoExistsAsync(string applicationNo)
        {
            return await _context.LoanApplications.AnyAsync(l => l.ApplicationNo == applicationNo);
        }
    }
}
