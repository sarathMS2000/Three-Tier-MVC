using DoctorAppointmentMVC.Services;
using Microsoft.AspNetCore.Mvc;
using DoctorAppointmentMVC.Models;
using DoctorAppointmentMVC.ViewModels;


namespace DoctorAppointmentMVC.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly IAppointmentApiClient _apiClient;
        public AppointmentController(IAppointmentApiClient apiClient)
        {
            _apiClient = apiClient;
        }
        // GET: /Appointments   
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10, string? mobileSearch = null)
        {
            if (!string.IsNullOrWhiteSpace(mobileSearch))
            {
                var mobileResults = await _apiClient.GetByMobileAsync(mobileSearch.Trim());
                ViewBag.MobileSearch = mobileSearch;
                return View(new PagedAppointmentsViewModel
                {
                    PageNumber = 1,
                    PageSize = mobileResults.Count,
                    TotalRecords = mobileResults.Count,
                    TotalPages = 1,
                    Data = mobileResults
                });
            }

            var pagedData = await _apiClient.GetAllAsync(pageNumber, pageSize);
            return View(pagedData);
        }
        // GET: /Appointments/Create
        public IActionResult Create()
        {
            return View(new AppointmentViewModel());
        }

        // POST: /Appointments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AppointmentViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            //var appointmentModel = new AppointmentViewModel
            //{
            //    Name = model.Name,
            //    MobileNumber = model.MobileNumber,
            //    AppointmentDate = model.AppointmentDate,
            //    Description = model.Description
            //};

            var (isSuccess, message) = await _apiClient.CreateAsync(model);
            if (!isSuccess)
            {
                ModelState.AddModelError(string.Empty, message);
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        // GET: /Appointments/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _apiClient.GetByIdAsync(id);
            if (appointment == null) return NotFound();
            return View(appointment);
        }

        // POST: /Appointments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AppointmentViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var (isSuccess, message) = await _apiClient.UpdateAsync(id, model);
            if (!isSuccess)
            {
                ModelState.AddModelError(string.Empty, message);
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        // POST: /Appointments/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _apiClient.DeleteAsync(id);
            TempData["SuccessMessage"] = "Appointment deleted.";
            return RedirectToAction(nameof(Index));
        }

    }
}
