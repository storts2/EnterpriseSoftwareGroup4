using Group4API.Models;
using Group4MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Group4MVC.Controllers;

public class JobController : Controller
{
    private readonly IApiService _apiService;

    public JobController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        IEnumerable<Job>? jobs = await _apiService.GetAllJobsAsync();

        return View(jobs);
    }
}
