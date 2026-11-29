using Group4API.Models;

namespace Group4MVC.Services;

// Made by Matthew
public interface IApiService
{
    Task<IEnumerable<Job>> GetAllJobsAsync();

    Task<Job> GetJobByIdAsync(int id);

    Task<Job> CreateJobAsync(Job job);

    Task<bool> DeleteJobByIdAsync(int id);
    
    Task<IEnumerable<Employee>> GetAllEmployeesAsync();

    Task<Employee> GetEmployeeByIdAsync(int id);

    Task<Employee> CreateEmployeeAsync(Employee job);

    Task<bool> DeleteEmployeeByIdAsync(int id);
}
