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
    }
}
