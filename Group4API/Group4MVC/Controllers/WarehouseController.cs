using Group4API.Models;
using Group4MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Group4MVC.Controllers
{
    public class WarehouseController : Controller
    {
        private readonly IApiService _apiService;

        public WarehouseController(IApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var shelves = await _apiService.ShowShelvesAsync();

            return View(shelves);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var shelf = await _apiService.GetShelfByIdAsync(id);

            if (shelf == null)
            {
                return NotFound();
            }
            
            return View(shelf);
        }

        [HttpGet]
        public async Task<IActionResult> EmptyShelves()
        {
            var shelves = await _apiService.GetEmptyShelvesAsync();
            return View(shelves);
        }

        [HttpGet]
        public async Task <IActionResult> Edit(int id)
        {
            if (id <= 0)
            {  return BadRequest();}

            var shelf = await _apiService.GetShelfByIdAsync(id);

            if (shelf == null)
            {  return NotFound(); }

            return View(shelf);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Warehouse shelf)
        {
            if (id <= 0 || id != shelf.ShelfID)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(shelf);
            }

            bool updated = await _apiService.UpdateShelfAsync(shelf);

            if (!updated) 
            {
                ModelState.AddModelError("", "The shelf could not be updated.");
                return View(shelf);
            }

            return RedirectToAction(nameof(Details), new { id });
        }
        public async Task<IActionResult> Reserve(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var shelf = await _apiService.GetShelfByIdAsync(id);

            if (shelf == null)
                { return NotFound(); }    
            
            if (!shelf.Empty || shelf.Reserved)
            {
                TempData["Error"] = "This shelf is unavailable for reservation.";
                return RedirectToAction(nameof(Details), new { id });
            }

            bool reserved = await _apiService.ReserveShelfAsync(shelf);

            if (!reserved)
            {
                TempData["Error"] = "The shelf could not be reserved.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
