using LoanApplicationMVC.Services;
using LoanApplicationMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LoanApplicationMVC.Controllers
{
    public class LoansController : Controller
    {
        private readonly ILoanApiClient _apiClient;

        public LoansController(ILoanApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        // GET: /Loans
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10, string? statusFilter = null, string? panSearch = null)
        {
            ViewBag.StatusFilter = statusFilter;
            ViewBag.PanSearch = panSearch;

            if (!string.IsNullOrWhiteSpace(panSearch))
            {
                var panResults = await _apiClient.GetByPanAsync(panSearch);
                return View(new PagedLoansViewModel
                {
                    PageNumber = 1,
                    PageSize = panResults.Count,
                    TotalRecords = panResults.Count,
                    TotalPages = 1,
                    Data = panResults
                });
            }

            var pagedLoans = await _apiClient.GetAllAsync(pageNumber, pageSize, statusFilter);
            return View(pagedLoans);
        }

        // GET: /Loans/Create
        public IActionResult Create()
        {
            return View(new CreateLoanViewModel());
        }

        // POST: /Loans/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateLoanViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var (isSuccess, message) = await _apiClient.SubmitAsync(model);
            if (!isSuccess)
            {
                ModelState.AddModelError(string.Empty, message);
                return View(model);
            }

            TempData["SuccessMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        // POST: /Loans/UpdateStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var (isSuccess, message) = await _apiClient.UpdateStatusAsync(id, status);
            TempData[isSuccess ? "SuccessMessage" : "ErrorMessage"] = message;
            return RedirectToAction(nameof(Index));
        }

        // POST: /Loans/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var (isSuccess, message) = await _apiClient.DeleteAsync(id);
            TempData[isSuccess ? "SuccessMessage" : "ErrorMessage"] = message;
            return RedirectToAction(nameof(Index));
        }
    }
}
