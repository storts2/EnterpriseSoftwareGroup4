using Group4API.Models;
using Newtonsoft.Json;

namespace Group4MVC.Services;

// Made by Matthew
public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<Job>> GetAllJobsAsync()
    {
        var response = await _httpClient.GetAsync("api/job");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<Job>>(jsonString);
        }
        return null;
    }

    public async Task<Job> GetJobByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/job/{id}");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Job>(jsonString);
        }
        return null;
    }

    public async Task<Job> CreateJobAsync(Job job)
    {
        var response = await _httpClient.PostAsJsonAsync("api/job", job);
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Job>(jsonString);
        }
        return null;
    }

    public async Task<bool> DeleteJobByIdAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/job/{id}");

        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
    {
        var response = await _httpClient.GetAsync("api/employee");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<Employee>>(jsonString);
        }
        return null;
    }

    public async Task<Employee> GetEmployeeByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/employee/{id}");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Employee>(jsonString);
        }
        return null;
    }

    public async Task<Employee> CreateEmployeeAsync(Employee employee)
    {
        var response = await _httpClient.PostAsJsonAsync("api/employee", employee);
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Employee>(jsonString);
        }
        return null;
    }

    public async Task<bool> DeleteEmployeeByIdAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/employee/{id}");

        return response.IsSuccessStatusCode;
    }
}
