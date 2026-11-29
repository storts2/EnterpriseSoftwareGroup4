using Group4API.Models;
using Group4MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Group4MVC.Controllers;

public class EmployeeController : Controller
{
    private readonly IApiService _apiService;

    public EmployeeController(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        IEnumerable<Employee>? employees = await _apiService.GetAllEmployeesAsync();

        return View(employees);
    }

    public async Task<IActionResult> Create(Employee employee)
    {
        await _apiService.CreateEmployeeAsync(employee);

        IEnumerable<Employee>? employees = await _apiService.GetAllEmployeesAsync();

        return View("Index", employees);
    }
}
