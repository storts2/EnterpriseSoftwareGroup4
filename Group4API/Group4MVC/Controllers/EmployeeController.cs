using Group4API.Models;
using Group4MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Group4MVC.Controllers;

// Made by Matthew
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

    public IActionResult AddEmployee()
    {
        return View();
    }

    public async Task<IActionResult> UpdateEmployee(int id)
    {
        Employee employee = await _apiService.GetEmployeeByIdAsync(id);

        return View(employee);
    }

    public async Task<IActionResult> Create(Employee employee)
    {
        if (!ModelState.IsValid)
        {
            return View("AddEmployee", employee);
        }

        await _apiService.CreateEmployeeAsync(employee);

        IEnumerable<Employee>? employees = await _apiService.GetAllEmployeesAsync();

        return View("Index", employees);
    }

    public async Task<IActionResult> Update(Employee employee)
    {
        if (!ModelState.IsValid)
        {
            return View("UpdateEmployee", employee);
        }

        await _apiService.UpdateEmployeeAsync(employee);

        IEnumerable<Employee>? employees = await _apiService.GetAllEmployeesAsync();

        return View("Index", employees);
    }

    public async Task<IActionResult> Delete(int id) 
    { 
        await _apiService.DeleteEmployeeByIdAsync(id);

        IEnumerable<Employee>? employees = await _apiService.GetAllEmployeesAsync();

        return View("Index", employees);
    }
}
