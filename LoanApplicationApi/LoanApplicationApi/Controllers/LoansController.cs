using System.Text.RegularExpressions;
using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LoanApplicationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class LoansController : ControllerBase
    {
        private readonly ILoanService _service;

        public LoansController(ILoanService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitApplicationAsync([FromBody] CreateLoanDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var (applicationNo, emiAmount) = await _service.SubmitApplicationAsync(dto);
            return StatusCode(StatusCodes.Status201Created, new
            {
                Message = "Loan application submitted successfully.",
                ApplicationNo = applicationNo,
                MonthlyEmi = emiAmount
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllApplicationsAsync([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, [FromQuery] string? status = null)
        {
            var result = await _service.GetAllApplicationsAsync(pageNumber, pageSize, status);
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetApplicationByIdAsync(int id)
        {
            var loan = await _service.GetApplicationByIdAsync(id);
            if (loan == null) return NotFound(new { Message = $"Loan application with ID {id} not found." });
            return Ok(loan);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateApplicationStatusAsync(int id, [FromBody] UpdateLoanStatusDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updated = await _service.UpdateApplicationStatusAsync(id, dto);
            if (!updated) return NotFound(new { Message = $"Loan application with ID {id} not found." });
            return Ok(new { Message = $"Application status updated to {dto.Status}." });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteApplicationAsync(int id)
        {
            var deleted = await _service.DeleteApplicationAsync(id);
            if (!deleted) return NotFound(new { Message = $"Loan application with ID {id} not found." });
            return Ok(new { Message = "Loan application deleted successfully." });
        }

        [HttpGet("{panNumber}")]
        public async Task<IActionResult> GetApplicationsByPanAsync(string panNumber)
        {
            if (!Regex.IsMatch(panNumber.ToUpper(), @"^[A-Z]{5}[0-9]{4}[A-Z]{1}$"))
                return BadRequest(new { Message = "Invalid PAN format (e.g., ABCDE1234F)." });

            var loans = await _service.GetApplicationsByPanAsync(panNumber);
            return Ok(loans);
        }
    }
}
