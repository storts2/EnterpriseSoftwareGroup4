using Group4API.Models;

namespace Group4MVC.Services;

public interface IApiService
{
    // Job methods - Matthew
    Task<IEnumerable<Job>> GetAllJobsAsync();
    Task<Job> GetJobByIdAsync(int id);
    Task<Job> CreateJobAsync(Job job);
    Task<Job> UpdateJobAsync(Job job);
    Task<bool> DeleteJobByIdAsync(int id);

    // Employee methods - Matthew
    Task<IEnumerable<Employee>> GetAllEmployeesAsync();
    Task<Employee> GetEmployeeByIdAsync(int id);
    Task<Employee> CreateEmployeeAsync(Employee employee);
    Task<Employee> UpdateEmployeeAsync(Employee employee);
    Task<bool> DeleteEmployeeByIdAsync(int id);

    // client methods - Johny
    Task<IEnumerable<Client>> GetAllClientsAsync();
    Task<Client> GetClientByIdAsync(int id);
    Task<Client> CreateClientAsync(Client client);
    Task<bool> DeleteClientByIdAsync(int id);
    Task<Client> UpdateClientAsync(Client client);

    // schedule methods - Johny
    Task<IEnumerable<Schedule>> GetAllSchedulesAsync();
    Task<Schedule> GetScheduleByIdAsync(int id);
    Task<Schedule> CreateScheduleAsync(Schedule schedule);
    Task<bool> DeleteScheduleByIdAsync(int id);
    Task<Schedule> UpdateScheduleAsync(Schedule schedule);

    // Payment methods - Johny
    Task<IEnumerable<Payment>> GetAllPaymentsAsync();
    Task<Payment> GetPaymentByIdAsync(int id);
    Task<Payment> CreatePaymentAsync(Payment payment);
    Task<bool> DeletePaymentByIdAsync(int id);
    Task<Payment> UpdatePaymentAsync(Payment payment);

    // Tool methods - Haseeb
    Task<IEnumerable<Tools>> GetAllToolsAsync();
    Task<Tools> GetToolsByIdAsync(int Id);
    Task<bool> CreateToolsAsync(Tools tool);
    Task<bool> DeleteToolAsync(int Id);
    Task<bool> UpdateToolAsync(int Id, Tools tool);

    // Vehicle methods - Haseeb
    Task<IEnumerable<Vehicle>?> GetAllVehiclesAsync();
    Task<Vehicle?> GetVehiclesByIdAsync(int Id);
    Task<Vehicle> CreateVehiclesAsync(Vehicle vehicle);
    Task<bool> DeleteVehicleAsync(int Id);
    Task<Vehicle> UpdateVehicleAsync(Vehicle vehicle);

    // Field Report methods - Nabeel
    Task<IEnumerable<FieldReport>> GetReportAsync();
    Task<FieldReport> GetReportByIdAsync(int id);
    Task<FieldReport> AddNewReportAsync(FieldReport fieldReport);

    // Material methods - Nabeel
    Task<IEnumerable<Material>> GetMaterialsAsync();
    Task<Material> GetMaterialByIdAsync(int id);
    Task<Material> CreateMaterialAsync(Material material);
    Task<bool> EditMaterialAsync(Material material);
    Task<bool> DeleteMaterialAsync(Material material);

    // Warehouse methods - Nabeel
    Task<IEnumerable<Warehouse>> ShowShelvesAsync();
    Task<Warehouse> GetShelfByIdAsync(int id);
    Task<IEnumerable<Warehouse>> GetEmptyShelvesAsync();
    Task<bool> UpdateShelfAsync(Warehouse shelf);
    Task<bool> ReserveShelfAsync(Warehouse shelf);
}