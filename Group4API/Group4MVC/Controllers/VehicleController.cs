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
        [HttpGet]
        public async Task<IActionResult> UpdateVehicle(int Id)
        {
            if (Id <= 0)
            {
                return BadRequest("Wrong vehicle Id provided.");
            }

            Vehicle? vehicle = await _apiService.GetVehiclesByIdAsync(Id);

            if (vehicle == null)
            {
                return NotFound();
            }

            return View(vehicle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateVehicle(Vehicle vehicle)
        {
            if (!ModelState.IsValid)
            {
                return View("AddVehicle", vehicle);
            }

            bool success = await _apiService.CreateVehiclesAsync(vehicle);
            if (!success)
            {
                ModelState.AddModelError("", "Vehicle creation cannot happen.");
                return View("AddVehicle", vehicle);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateVehicle(int Id, Vehicle vehicle)
        {
            if (Id <= 0 || Id != vehicle.VehicleId)
            {
                return BadRequest("The wrong vehicle Id is provided.");
            }

            if (!ModelState.IsValid)
            {
                return View(vehicle);
            }

            bool success = await _apiService.UpdateVehicleAsync(Id, vehicle);

            if (!success)
            {
                ModelState.AddModelError("", "The vehicle cannot be updated.");
                return View(vehicle);
            }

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
