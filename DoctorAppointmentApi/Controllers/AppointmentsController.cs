using System.Text.RegularExpressions;
using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DoctorAppointmentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _service;

        public AppointmentsController(IAppointmentService service)
        {
            _service = service;
        }

        // API 1: Create Appointment
        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] CreateAppointmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var bookingReference = await _service.CreateAppointmentAsync(dto);

            return StatusCode(StatusCodes.Status201Created, new
            {
                Message = "Appointment booked successfully.",
                BookingReference = bookingReference
            });
        }

        // API 2: Get All Appointments (Paginated, Latest First)
        [HttpGet]
        public async Task<IActionResult> GetAllAppointments([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var result = await _service.GetAllAppointmentsAsync(pageNumber, pageSize);
            return Ok(result);
        }

        // API 3: Get Appointment by ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAppointmentById(int id)
        {
            var appointment = await _service.GetAppointmentByIdAsync(id);
            if (appointment == null)
                return NotFound(new { Message = $"Appointment with ID {id} not found." });

            return Ok(appointment);
        }

        // API 4: Update Appointment
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateAppointment(int id, [FromBody] UpdateAppointmentDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var isUpdated = await _service.UpdateAppointmentAsync(id, dto);
            if (!isUpdated)
                return NotFound(new { Message = $"Appointment with ID {id} not found." });

            return Ok(new { Message = "Appointment updated successfully." });
        }

        // API 5: Delete Appointment
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAppointment(int id)
        {
            var isDeleted = await _service.DeleteAppointmentAsync(id);
            if (!isDeleted)
                return NotFound(new { Message = $"Appointment with ID {id} not found." });

            return Ok(new { Message = "Appointment deleted successfully." });
        }

        // API 6: Get Appointments by Mobile Number
        [HttpGet("{mobileNumber}")]
        public async Task<IActionResult> GetAppointmentsByMobile(string mobileNumber)
        {
            if (!Regex.IsMatch(mobileNumber, @"^\d{10}$"))
                return BadRequest(new { Message = "Mobile number must contain exactly 10 digits." });

            var appointments = await _service.GetAppointmentsByMobileAsync(mobileNumber);
            return Ok(appointments);
        }
    }
}
