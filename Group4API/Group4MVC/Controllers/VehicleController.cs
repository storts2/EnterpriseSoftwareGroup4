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

            return View(vehicles ?? Enumerable.Empty<Vehicle>());
        }

        public IActionResult AddVehicle()
        {
            return View();
        }

        public async Task<IActionResult> CreateVehicle(Vehicle vehicle)
        {
            if (!ModelState.IsValid)
            {
                return View("AddVehicle", vehicle);
            }

            await _apiService.CreateVehiclesAsync(vehicle);

            IEnumerable<Vehicle>? vehicles = await _apiService.GetAllVehiclesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> UpdateVehicle(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid vehicle ID.");
            }

            Vehicle? vehicle =
                await _apiService.GetVehiclesByIdAsync(id);

            if (vehicle == null)
            {
                return NotFound("Vehicle not found.");
            }

            return View(vehicle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateVehicle(Vehicle vehicle)
        {
            if (vehicle.VehicleId <= 0)
            {
                return BadRequest("Invalid vehicle ID.");
            }

            if (!ModelState.IsValid)
            {
                return View(vehicle);
            }

            try
            {
                await _apiService.UpdateVehicleAsync(vehicle);

                TempData["Success"] =
                    "Vehicle updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Failed to update vehicle: " + ex.Message);

                return View(vehicle);
            }
        }
        [HttpGet]
        public async Task<IActionResult> DeleteVehicle(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid vehicle ID.");
            }

            // Retrieve ONE vehicle, not the entire list.
            Vehicle? vehicle =
                await _apiService.GetVehiclesByIdAsync(id);

            if (vehicle == null)
            {
                return NotFound("Vehicle not found.");
            }

            // Pass the individual vehicle to the view.
            return View(vehicle);
        }

        [HttpPost]
        [ActionName("DeleteVehicle")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVehicleConfirmed(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid vehicle ID.");
            }

            try
            {
                bool deleted =
                    await _apiService.DeleteVehicleAsync(id);

                if (!deleted)
                {
                    return NotFound("Vehicle not found.");
                }

                TempData["Success"] =
                    "Vehicle deleted successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                TempData["Error"] =
                    "Unable to delete the vehicle. Check the API logs.";

                return RedirectToAction(nameof(Index));
            }
        }
    }
}
