using Group4API.Models;
using Group4MVC.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Mvc;

namespace Group4MVC.Controllers
{
    public class MaterialController : Controller
    {
        private readonly IApiService _apiService;

        public MaterialController(IApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var materials = await _apiService.GetMaterialsAsync();

            return View(materials);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var material = await _apiService.GetMaterialByIdAsync(id);

            if (material == null)
            {
                return NotFound();
            }

            return View(material);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Material material)
        {
            if (!ModelState.IsValid)
            {
                return View(material);
            }

            var createdMaterial = await _apiService.CreateMaterialAsync(material);

            if (createdMaterial == null)
            {
                ModelState.AddModelError("", "The material could not be created.");
                return View(material);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var material = await _apiService.GetMaterialByIdAsync(id);

            if(material == null)
            {
                return NotFound();
            }

            return View(material);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Material material)
        {
            if (!ModelState.IsValid)
            {
                return View(material);
            }

            bool updated = await _apiService.EditMaterialAsync(material);

            if (!updated)
            {
                ModelState.AddModelError("", "The material could not be updated.");
                return View(material);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {  return BadRequest();}

            var material = await _apiService.GetMaterialByIdAsync(id);

            if (material == null)
            {
                return NotFound();
            }

            return View(material);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
                { return BadRequest(); }

            var material = await _apiService.GetMaterialByIdAsync(id);

            if (material == null)
            {
                return NotFound();
            }
            
            bool deleted = await _apiService.DeleteMaterialAsync(material);

            if (!deleted)
            {
                ModelState.AddModelError("", "The material could not be deleted.");
                return View("Delete", material);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
