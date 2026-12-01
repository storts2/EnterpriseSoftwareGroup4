using Group4API.Models;
using Group4MVC.Services;
using Microsoft.AspNetCore.Mvc;
using Group4API.Models;

namespace Group4MVC.Controllers
{
    public class FieldReportController : Controller
    {
        private readonly IApiService _apiService;
        public FieldReportController(IApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var response = await _apiService.GetReportAsync();

            return View(response);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var report = await _apiService.GetReportByIdAsync(id);

            if (report == null)
            {
                return NotFound();
            }

            return View(report);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(FieldReport fieldReport)
        {
            if (!ModelState.IsValid)
            {
                return View(fieldReport);
            }

            var createdReport = await _apiService.AddNewReportAsync(fieldReport);

            if (createdReport == null)
            {
                ModelState.AddModelError("", "The field report could not be saved.");
                return View(fieldReport);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var report = await _apiService.GetReportByIdAsync(id);

            if (report == null)
                return NotFound();

            return View(report);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, FieldReport report)
        {
            if (id <= 0 || id != report.ReportID)
                return BadRequest("The report IDs do not match.");

            if (!ModelState.IsValid)
                return View(report);

            bool updated = await _apiService.UpdateReportAsync(report);

            if (!updated)
            {
                ModelState.AddModelError("",
                    "The report could not be updated. Check that the report and employee still exist.");
                return View(report);
            }

            return RedirectToAction(nameof(Details), new { id = report.ReportID });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var report = await _apiService.GetReportByIdAsync(id);

            if (report == null)
                return NotFound();

            return View(report);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
                return BadRequest("Invalid report ID.");

            bool deleted = await _apiService.DeleteReportAsync(id);

            if (deleted)
                return RedirectToAction(nameof(Index));

            var report = await _apiService.GetReportByIdAsync(id);

            if (report == null)
                return NotFound();

            ModelState.AddModelError("", "The report could not be deleted.");
            return View("Delete", report);
        }
    }
}
