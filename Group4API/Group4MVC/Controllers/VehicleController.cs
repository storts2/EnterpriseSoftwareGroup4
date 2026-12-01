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
        public async Task<IActionResult> UpdateVehicle(int Id)
        {
            if (Id <= 0)
            {
                return BadRequest();
            }

            Vehicle? vehicle =
                await _apiService.GetVehiclesByIdAsync(Id);

            if (vehicle == null)
            {
                return NotFound();
            }

            return View(vehicle);
        }

        public async Task<IActionResult> DeleteVehicle(int Id)
        {
            await _apiService.DeleteVehicleAsync(Id);

            IEnumerable<Vehicle>? vehicle = await _apiService.GetAllVehiclesAsync();

            return View(vehicle);
        }
    }
}
