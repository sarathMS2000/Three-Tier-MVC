using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using DataAccess.Entities;
using DataAccess.Interfaces;

namespace BusinessLogic.Services
{
    public class LoanService : ILoanService
    {
        private readonly ILoanRepository _repository;

        public LoanService(ILoanRepository repository)
        {
            _repository = repository;
        }

        public async Task<(string ApplicationNo, decimal EmiAmount)> SubmitApplicationAsync(CreateLoanDto dto)
        {
            string normalizedPan = dto.PanNumber.Trim().ToUpper();

            // Rule 1: Max 2 active (Pending or Approved) loans per PAN
            int activeLoans = await _repository.GetActiveLoansCountByPanAsync(normalizedPan);
            if (activeLoans >= 2)
                throw new InvalidOperationException("Maximum limit of 2 active (Pending/Approved) loan applications reached for this PAN.");

            // Rule 2: Loan amount cannot exceed 20x monthly income
            decimal maxEligibleAmount = dto.MonthlyIncome * 20;
            if (dto.LoanAmount > maxEligibleAmount)
                throw new InvalidOperationException($"Loan amount exceeds maximum eligible limit of {maxEligibleAmount:N2} (20x monthly income).");

            // Rule 3: Calculate EMI at 10.5% annual interest rate
            decimal emi = CalculateMonthlyEmi(dto.LoanAmount, 10.5m, dto.TenureMonths);

            // Rule 4: Generate unique Application Number
            string appNo = await GenerateUniqueApplicationNoAsync();

            var loan = new LoanApplication
            {
                ApplicationNo = appNo,
                ApplicantName = dto.ApplicantName.Trim(),
                PanNumber = normalizedPan,
                MonthlyIncome = dto.MonthlyIncome,
                LoanAmount = dto.LoanAmount,
                TenureMonths = dto.TenureMonths,
                EmiAmount = emi,
                Status = "Pending",
                AppliedDate = DateTime.Now
            };

            await _repository.AddAsync(loan);
            return (appNo, emi);
        }

        public async Task<PagedResponseDto<LoanResponseDto>> GetAllApplicationsAsync(int pageNumber, int pageSize, string? status)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? 10 : (pageSize > 100 ? 100 : pageSize);

            var (items, totalCount) = await _repository.GetAllPagedAsync(pageNumber, pageSize, status);

            return new PagedResponseDto<LoanResponseDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Data = items.Select(MapToDto)
            };
        }

        public async Task<LoanResponseDto?> GetApplicationByIdAsync(int id)
        {
            var loan = await _repository.GetByIdAsync(id);
            return loan == null ? null : MapToDto(loan);
        }

        public async Task<bool> UpdateApplicationStatusAsync(int id, UpdateLoanStatusDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            if (existing.Status != "Pending")
                throw new InvalidOperationException($"Cannot change status because application is already '{existing.Status}'.");

            existing.Status = dto.Status;
            await _repository.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteApplicationAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            if (existing.Status != "Pending")
                throw new InvalidOperationException("Only 'Pending' loan applications can be deleted.");

            await _repository.DeleteAsync(existing);
            return true;
        }

        public async Task<IEnumerable<LoanResponseDto>> GetApplicationsByPanAsync(string panNumber)
        {
            var loans = await _repository.GetByPanNumberAsync(panNumber.Trim().ToUpper());
            return loans.Select(MapToDto);
        }

        private static decimal CalculateMonthlyEmi(decimal principal, decimal annualRate, int months)
        {
            double p = (double)principal;
            double r = (double)(annualRate / 12m / 100m);
            double factor = Math.Pow(1 + r, months);
            double emi = (p * r * factor) / (factor - 1);
            return Math.Round((decimal)emi, 2);
        }

        private async Task<string> GenerateUniqueApplicationNoAsync()
        {
            string appNo;
            do
            {
                string datePart = DateTime.Now.ToString("yyyyMMdd");
                string randomPart = Guid.NewGuid().ToString("N")[..5].ToUpper();
                appNo = $"LN-{datePart}-{randomPart}";
            }
            while (await _repository.ApplicationNoExistsAsync(appNo));

            return appNo;
        }

        private static LoanResponseDto MapToDto(LoanApplication l) => new()
        {
            ApplicationId = l.ApplicationId,
            ApplicationNo = l.ApplicationNo,
            ApplicantName = l.ApplicantName,
            PanNumber = l.PanNumber,
            MonthlyIncome = l.MonthlyIncome,
            LoanAmount = l.LoanAmount,
            TenureMonths = l.TenureMonths,
            EmiAmount = l.EmiAmount,
            Status = l.Status,
            AppliedDate = l.AppliedDate
        };
    }
}
