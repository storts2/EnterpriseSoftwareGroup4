using Group4API.Models;
using Group4MVC.Services;
using Group4MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Group4MVC.Controllers;

// Made By Matthew
public class JobController : Controller
{
    private readonly IApiService _apiService;

    public JobController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        IEnumerable<Job> jobs = await _apiService.GetAllJobsAsync();
        IEnumerable<Client> clients = await _apiService.GetAllClientsAsync();
        IEnumerable<Material> materials = await _apiService.GetMaterialsAsync();
        IEnumerable<Tools> tools = await _apiService.GetAllToolsAsync();
        IEnumerable<Vehicle> vehicles = await _apiService.GetAllVehiclesAsync();

        List<DisplayJobsViewModel> viewModels = jobs.Select(job => new DisplayJobsViewModel
        {
            Job = job,

            ClientName = clients
                .Where(c => c.ClientId == job.ClientId)
                .Select(c => $"{c.FirstName} {c.LastName}")
                .FirstOrDefault() ?? "Unknown Client",

            Materials = materials
                .Where(m => job.MaterialIds.Contains(m.MaterialID))
                .Select(m => m.Name)
                .ToList(),

            Tools = tools
                .Where(t => job.ToolIds.Contains(t.ToolId))
                .Select(t => t.Name)
                .ToList(),

            Vehicles = vehicles
                .Where(v => job.VehicleIds.Contains(v.VehicleId))
                .Select(v => v.LicensePlate)
                .ToList()

        }).ToList();

        return View(viewModels);
    }

    public async Task<IActionResult> AddJob()
    {
        CreateJobViewModel viewModel = new CreateJobViewModel();

        viewModel.Materials = await _apiService.GetMaterialsAsync();
        viewModel.Tools = await _apiService.GetAllToolsAsync();
        viewModel.Vehicles = await _apiService.GetAllVehiclesAsync();
        viewModel.Clients = await _apiService.GetAllClientsAsync();

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateJobViewModel viewModel)
    {
        Job job = viewModel.Job;

        job.MaterialIds = viewModel.SelectedMaterialIds;
        job.ToolIds = viewModel.SelectedToolIds;
        job.VehicleIds = viewModel.SelectedVehicleIds;

        await _apiService.CreateJobAsync(job);

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> UpdateJob(int id)
    {
        CreateJobViewModel viewModel = new CreateJobViewModel();

        viewModel.Job = await _apiService.GetJobByIdAsync(id);

        viewModel.Materials = await _apiService.GetMaterialsAsync();
        viewModel.Tools = await _apiService.GetAllToolsAsync();
        viewModel.Vehicles = await _apiService.GetAllVehiclesAsync();
        viewModel.Clients = await _apiService.GetAllClientsAsync();

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Update(CreateJobViewModel viewModel)
    {
        Job job = viewModel.Job;

        job.MaterialIds = viewModel.SelectedMaterialIds;
        job.ToolIds = viewModel.SelectedToolIds;
        job.VehicleIds = viewModel.SelectedVehicleIds;

        await _apiService.UpdateJobAsync(job);

        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        await _apiService.DeleteJobByIdAsync(id);

        return RedirectToAction("Index");
    }
}
