using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DataAccess.Entities
{
    [Table("LOAN_APPLICATIONS")]
    public class LoanApplication
    {
        [Key]
        [Column("APPLICATION_ID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ApplicationId { get; set; }

        [Required, MaxLength(20), Column("APPLICATION_NO")]
        public string ApplicationNo { get; set; } = string.Empty;

        [Required, MaxLength(100), Column("APPLICANT_NAME")]
        public string ApplicantName { get; set; } = string.Empty;

        [Required, MaxLength(10), Column("PAN_NUMBER")]
        public string PanNumber { get; set; } = string.Empty;

        [Required, Column("MONTHLY_INCOME", TypeName = "decimal(18,2)")]
        public decimal MonthlyIncome { get; set; }

        [Required, Column("LOAN_AMOUNT", TypeName = "decimal(18,2)")]
        public decimal LoanAmount { get; set; }

        [Required, Column("TENURE_MONTHS")]
        public int TenureMonths { get; set; }

        [Required, Column("EMI_AMOUNT", TypeName = "decimal(18,2)")]
        public decimal EmiAmount { get; set; }

        [Required, MaxLength(20), Column("STATUS")]
        public string Status { get; set; } = "Pending";

        [Required, Column("APPLIED_DATE")]
        public DateTime AppliedDate { get; set; } = DateTime.Now;
    }
}
