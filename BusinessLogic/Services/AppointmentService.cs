using BusinessLogic.DTOs;
using BusinessLogic.Interfaces;
using DataAccess.Entities;
using DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;

        public AppointmentService(IAppointmentRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> CreateAppointmentAsync(CreateAppointmentDto dto)
        {
            if (dto.AppointmentDate.Date < DateTime.Today)
                throw new ArgumentException("Appointment date cannot be in the past.");

            // Rule 1: Maximum 100 appointments allowed per day
            int dailyTotal = await _repository.GetDailyAppointmentCountAsync(dto.AppointmentDate);
            if (dailyTotal >= 100)
                throw new InvalidOperationException("Maximum limit of 100 appointments reached for the selected date.");

            // Rule 2: A mobile number can book a maximum of 3 appointments per day
            int mobileDailyTotal = await _repository.GetDailyMobileAppointmentCountAsync(dto.MobileNumber, dto.AppointmentDate);
            if (mobileDailyTotal >= 3)
                throw new InvalidOperationException("A mobile number can book a maximum of 3 appointments per day.");

            // Rule 3: Generate unique Booking Reference Number (max 20 chars)
            string bookingRef = await GenerateUniqueBookingReferenceAsync();

            var appointment = new Appointment
            {
                BookingReference = bookingRef,
                Name = dto.Name.Trim(),
                MobileNumber = dto.MobileNumber.Trim(),
                AppointmentDate = dto.AppointmentDate,
                Description = dto.Description.Trim(),
                Status = "Open",
                CreatedDate = DateTime.Now
            };

            await _repository.AddAsync(appointment);
            return bookingRef;
        }

        public async Task<PagedResponseDto<AppointmentResponseDto>> GetAllAppointmentsAsync(int pageNumber, int pageSize)
        {
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? 10 : (pageSize > 100 ? 100 : pageSize);

            var (items, totalCount) = await _repository.GetAllPagedAsync(pageNumber, pageSize);

            return new PagedResponseDto<AppointmentResponseDto>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                Data = items.Select(MapToDto)
            };
        }

        public async Task<AppointmentResponseDto?> GetAppointmentByIdAsync(int id)
        {
            var appointment = await _repository.GetByIdAsync(id);
            return appointment == null ? null : MapToDto(appointment);
        }

        public async Task<bool> UpdateAppointmentAsync(int id, UpdateAppointmentDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            // Validate daily limits if date or mobile number changed
            if (existing.AppointmentDate.Date != dto.AppointmentDate.Date)
            {
                int dailyTotal = await _repository.GetDailyAppointmentCountAsync(dto.AppointmentDate);
                if (dailyTotal >= 100)
                    throw new InvalidOperationException("Maximum limit of 100 appointments reached for the new date.");
            }

            if (existing.AppointmentDate.Date != dto.AppointmentDate.Date || existing.MobileNumber != dto.MobileNumber)
            {
                int mobileDailyTotal = await _repository.GetDailyMobileAppointmentCountAsync(dto.MobileNumber, dto.AppointmentDate);
                if (mobileDailyTotal >= 3)
                    throw new InvalidOperationException("This mobile number has already reached the 3 appointments per day limit.");
            }

            existing.Name = dto.Name.Trim();
            existing.MobileNumber = dto.MobileNumber.Trim();
            existing.AppointmentDate = dto.AppointmentDate;
            existing.Description = dto.Description.Trim();
            existing.Status = dto.Status.Trim();

            await _repository.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteAppointmentAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            await _repository.DeleteAsync(existing);
            return true;
        }

        public async Task<IEnumerable<AppointmentResponseDto>> GetAppointmentsByMobileAsync(string mobileNumber)
        {
            var appointments = await _repository.GetByMobileNumberAsync(mobileNumber);
            return appointments.Select(MapToDto);
        }

        private async Task<string> GenerateUniqueBookingReferenceAsync()
        {
            string reference;
            do
            {
                // Format: APT-YYYYMMDD-XXXXX (18 chars total, fits VARCHAR2(20))
                string datePart = DateTime.Now.ToString("yyyyMMdd");
                string randomPart = Guid.NewGuid().ToString("N")[..5].ToUpper();
                reference = $"APT-{datePart}-{randomPart}";
            }
            while (await _repository.BookingReferenceExistsAsync(reference));

            return reference;
        }

        private static AppointmentResponseDto MapToDto(Appointment a) => new()
        {
            AppointmentId = a.AppointmentId,
            BookingReference = a.BookingReference,
            Name = a.Name,
            MobileNumber = a.MobileNumber,
            AppointmentDate = a.AppointmentDate,
            Description = a.Description,
            Status = a.Status,
            CreatedDate = a.CreatedDate
        };
    }
}
