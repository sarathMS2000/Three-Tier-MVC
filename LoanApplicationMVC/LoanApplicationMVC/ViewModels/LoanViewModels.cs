using System.ComponentModel.DataAnnotations;

namespace LoanApplicationMVC.ViewModels
{
    public class CreateLoanViewModel
    {
        [Required(ErrorMessage = "Applicant name is required.")]
        [MaxLength(100)]
        [Display(Name = "Applicant Name")]
        public string ApplicantName { get; set; } = string.Empty;

        [Required(ErrorMessage = "PAN number is required.")]
        [RegularExpression(@"^[A-Za-z]{5}[0-9]{4}[A-Za-z]{1}$", ErrorMessage = "Invalid PAN format (e.g., ABCDE1234F).")]
        [Display(Name = "PAN Number")]
        public string PanNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Monthly income is required.")]
        [Range(1000, 100000000, ErrorMessage = "Monthly income must be at least 1,000.")]
        [Display(Name = "Monthly Income (₹)")]
        public decimal MonthlyIncome { get; set; }

        [Required(ErrorMessage = "Loan amount is required.")]
        [Range(5000, 500000000, ErrorMessage = "Loan amount must be at least 5,000.")]
        [Display(Name = "Loan Amount (₹)")]
        public decimal LoanAmount { get; set; }

        [Required(ErrorMessage = "Tenure is required.")]
        [Range(6, 60, ErrorMessage = "Tenure must be between 6 and 60 months.")]
        [Display(Name = "Tenure (Months)")]
        public int TenureMonths { get; set; } = 12;
    }

    public class LoanItemViewModel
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

    public class PagedLoansViewModel
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public List<LoanItemViewModel> Data { get; set; } = new();
    }

    public class SubmitLoanApiResponse
    {
        public string Message { get; set; } = string.Empty;
        public string? ApplicationNo { get; set; }
        public decimal MonthlyEmi { get; set; }
    }
}
