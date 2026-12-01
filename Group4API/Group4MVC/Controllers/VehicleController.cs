using Group4API.Models;
using Group4MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Group4MVC.Controllers
{
    public class VehicleController : Controller
    {
        private readonly IApiService _apiService;
        public VehicleController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<Vehicle>? vehicles = await _apiService.GetAllVehiclesAsync();

            return View(vehicles);
        }

        public IActionResult AddVehicle()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateVehicle(Vehicle vehicle)
        {
            if (!ModelState.IsValid)
            {
                return View("AddVehicle", vehicle);
            }

            await _apiService.CreateVehiclesAsync(vehicle);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateVehicle(Vehicle vehicle)
        {
            if (vehicle == null)
            {
                return BadRequest("The wrong vehicle information is provided.");
            }

            if (!ModelState.IsValid)
            {
                return View(vehicle);
            }

            await _apiService.UpdateVehicleAsync(vehicle);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVehicle(int Id)
        {
            if (Id <= 0)
            {
                return BadRequest("Wrong vehicle Id provided.");
            }

            bool success = await _apiService.DeleteVehicleAsync(Id);

            if (!success)
            {
                TempData["Error"] = "Cannot delete the vehicle.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
