using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Entities
{
    [Table("APPOINTMENTS")]
    public class Appointment
    {
        [Key]
        [Column("APPOINTMENT_ID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AppointmentId { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("BOOKING_REFERENCE")]
        public string BookingReference { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("NAME")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        [Column("MOBILE_NUMBER")]
        public string MobileNumber { get; set; } = string.Empty;

        [Required]
        [Column("APPOINTMENT_DATE")]
        public DateTime AppointmentDate { get; set; }

        [Required]
        [MaxLength(500)]
        [Column("DESCRIPTION")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        [Column("STATUS")]
        public string Status { get; set; } = "Open";

        [Required]
        [Column("CREATED_DATE")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}

