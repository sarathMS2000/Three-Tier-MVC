using System.ComponentModel.DataAnnotations;

namespace DoctorAppointmentMVC.Models
{
    public class AppointmentViewModel
    {
        public int AppointmentId { get; set; }
        public string BookingReference { get; set; } = string.Empty;

        [Required(ErrorMessage = "Patient name is required.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile number must be exactly 10 digits.")]
        [Display(Name = "Mobile Number")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Appointment date is required.")]
        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Description is required.")]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Open";
        public DateTime CreatedDate { get; set; }
    }

    public class UpdateAppointmentViewModel
    {
        public int AppointmentId { get; set; }
        public string BookingReference { get; set; } = string.Empty;

        [Required(ErrorMessage = "Patient name is required.")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile number is required.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile number must be exactly 10 digits.")]
        [Display(Name = "Mobile Number")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Appointment date is required.")]
        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; } = DateTime.Today.AddDays(1);

        [Required(ErrorMessage = "Description is required.")]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = "Open";
        public DateTime CreatedDate { get; set; }
    }
    public class PagedAppointmentsViewModel
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }
        public List<AppointmentViewModel> Data { get; set; } = new();
    }

    public class ApiResponseMessage
    {
        public string Message { get; set; } = string.Empty;
        public string? BookingReference { get; set; }
    }
}
