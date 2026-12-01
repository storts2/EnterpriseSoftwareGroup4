using Group4API.Models;
using Group4MVC.Services;
using Microsoft.AspNetCore.Mvc;
// made by Johny
namespace Group4MVC.Controllers
{
    public class ClientController : Controller
    {
        private readonly IApiService _apiService;

        public ClientController(IApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<Client>? clients = await _apiService.GetAllClientsAsync();
            return View(clients);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            var client = await _apiService.GetClientByIdAsync(id);
            return View(client);
        }


        [HttpPost]
        public async Task<IActionResult> Create(Client client)
        {
            await _apiService.CreateClientAsync(client);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Update(Client client)
        {
            await _apiService.UpdateClientAsync(client);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _apiService.DeleteClientByIdAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Details(int id)
        {
            Client client = await _apiService.GetClientByIdAsync(id);
            return View(client);
        }
    }
}
