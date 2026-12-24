using System.ComponentModel.DataAnnotations;

namespace BusinessLogic.DTOs
{
    public class CreateLoanDto
    {
        [Required, MaxLength(100)]
        public string ApplicantName { get; set; } = string.Empty;

        [Required, RegularExpression(@"^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN format (e.g., ABCDE1234F).")]
        public string PanNumber { get; set; } = string.Empty;

        [Required, Range(1000, 100000000, ErrorMessage = "Monthly income must be greater than 1000.")]
        public decimal MonthlyIncome { get; set; }

        [Required, Range(5000, 500000000, ErrorMessage = "Loan amount must be at least 5000.")]
        public decimal LoanAmount { get; set; }

        [Required, Range(6, 60, ErrorMessage = "Tenure must be between 6 and 60 months.")]
        public int TenureMonths { get; set; }
    }

    public class UpdateLoanStatusDto
    {
        [Required, RegularExpression("^(Approved|Rejected)$", ErrorMessage = "Status must be either 'Approved' or 'Rejected'.")]
        public string Status { get; set; } = string.Empty;
    }

    public class LoanResponseDto
    {
        public int ApplicationId { get; set; }
        public string ApplicationNo { get; set; } = string.Empty;
        public string ApplicantName { get; set; } = string.Empty;
        public string PanNumber { get; set; } = string.Empty;
        public decimal MonthlyIncome { get; set; }
        public decimal LoanAmount { get; set; }
        public int TenureMonths { get; set; }
        public decimal EmiAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime AppliedDate { get; set; }
    }

    public class PagedResponseDto<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public IEnumerable<T> Data { get; set; } = new List<T>();
    }
}
