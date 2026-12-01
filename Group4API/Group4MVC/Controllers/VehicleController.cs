using Group4API.Models;
using Group4MVC.Services;
using Microsoft.AspNetCore.Mvc;
using Group4MVC.ViewModels;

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

        [HttpGet]
        public IActionResult AddVehicle()
        {
            return View(new AddVehicleViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateVehicle(AddVehicleViewModel form)
        {
            if (!ModelState.IsValid)
            {
                return View("AddVehicle", form);
            }

            var vehicle = new Vehicle
            {
                Make = form.Make!.Trim(),
                Model = form.Model!.Trim(),
                Year = form.Year!.Value
            };

            try
            {
                await _apiService.CreateVehiclesAsync(vehicle);
                TempData["Success"] = "Vehicle added successfully.";
                IEnumerable<Vehicle>? vehicles = await _apiService.GetAllVehiclesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Can't save the vehicle" +
                    "Verify the functioning of the API's performance and try again.");
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError(string.Empty,
                    "Please try again as the request has timed out.");
            }
            catch (InvalidOperationException)
            {
                ModelState.AddModelError(string.Empty,
                    "When trying to save the vehicle " +
                    "An unexpected response was returned by the API.");
            }
            catch (Newtonsoft.Json.JsonException)
            {
                ModelState.AddModelError(string.Empty,
                    "Please try again because " +
                    "invalid vehicle data was returned by the " +
                    "API.");
            }
            return View("AddVehicle", form);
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
