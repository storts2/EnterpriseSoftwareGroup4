using Group4API.Models;
using Group4MVC.Services;
using Microsoft.AspNetCore.Mvc;
using Group4MVC.ViewModels;

namespace Group4MVC.Controllers
{
    public class ToolController : Controller
    {
        private readonly IApiService _apiService;
        public ToolController(IApiService apiService)
        {
            _apiService = apiService ?? throw new ArgumentNullException(nameof(apiService));
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            IEnumerable<Tools>? tools = await _apiService.GetAllToolsAsync();

            return View(tools);
        }
        [HttpGet]
        public IActionResult AddTool()
        {
            return View(new AddToolViewModel());
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTool(AddToolViewModel form)
        {
            if (!ModelState.IsValid)
            {
                return View("AddTool", form);
            }

            var tool = new Tools
            {
                Name = form.Name!.Trim(),
                Description = form.Description!.Trim(),
                Category = form.Category!.Trim(),
                Brand = form.Brand!.Trim(),
                Quantity = form.Quantity!.Value
            };

            try
            {
                bool success =
                    await _apiService.CreateToolsAsync(tool);

                if (!success)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "Unable to save the tool. " +
                        "Please check the details and try again.");

                    return View("AddTool", form);
                }

                TempData["Success"] =
                    "Tool added successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to contact the API. " +
                    "Please check that it is running.");
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "The tool request timed out. Please try again.");
            }

            return View("AddTool", form);
        }
        [HttpGet]
        public async Task<IActionResult> UpdateTool(int Id)
        {
            if (Id <= 0)
            {
                return BadRequest("Wrong tool Id provided.");
            }

            Tools? tool = await _apiService.GetToolsByIdAsync(Id);

            if (tool == null)
            {
                return NotFound();
            }

            return View(tool);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTool(Tools tool)
        {
            if (!ModelState.IsValid)
            {
                return View("AddTool", tool);
            }

            bool success = await _apiService.CreateToolsAsync(tool);
            if (!success)
            {
                ModelState.AddModelError("", "Tool creation cannot happen.");
                return View("AddTool", tool);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateTool(int Id, Tools tool)
        {
            if (Id <= 0 || Id != tool.ToolId)
            {
                return BadRequest("The wrong tool Id is provided.");
            }

            if (!ModelState.IsValid)
            {
                return View(tool);
            }

            try
            {
                bool success =
                    await _apiService.UpdateToolAsync(Id, tool);

                if (!success)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        "The tool cannot be updated.");

                    return View(tool);
                }

                TempData["Success"] =
                    "Tool updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException ex)
            {
                string message = ex.StatusCode switch
                {
                    System.Net.HttpStatusCode.NotFound =>
                        "The tool no longer exists.",

                    System.Net.HttpStatusCode.BadRequest =>
                        "Invalid tool information provided.",

                    _ => "Unable to update the tool. Please try again."
                };

                ModelState.AddModelError(string.Empty, message);
            }
            catch (TaskCanceledException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "The request timed out. Please try again.");
            }

            return View(tool);
        }

        [HttpGet]
        [ActionName("DeleteTool")]
        public async Task<IActionResult> ConfirmDeleteTool(int id)
        {
            if (id <= 0)
                return BadRequest("Wrong tool ID provided.");

            var tool = await _apiService.GetToolsByIdAsync(id);

            if (tool == null)
                return NotFound($"Tool {id} could not be found.");

            return View("DeleteTool", tool);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTool(int Id)
        {
            if (Id <= 0)
            {
                return BadRequest("Wrong tool Id provided.");
            }

            bool success = await _apiService.DeleteToolAsync(Id);

            if (!success)
            {
                TempData["Error"] = "Cannot delete the tool.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
