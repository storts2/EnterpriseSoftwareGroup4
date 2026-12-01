using Group4API.Models;
using Newtonsoft.Json;
using System.Text;

namespace Group4MVC.Services;
public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // job methods - Matthew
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

    public async Task<Job> UpdateJobAsync(Job job)
    {
        var response = await _httpClient.PutAsJsonAsync("api/job", job);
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

    // Employee Methods - Matthew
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

    public async Task<Employee> UpdateEmployeeAsync(Employee employee)
    {
        var response = await _httpClient.PutAsJsonAsync("api/employee", employee);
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

    // client, payment, and schedule methods - Johny helped
    public async Task<IEnumerable<Client>> GetAllClientsAsync()
    {
        var response = await _httpClient.GetAsync("api/client");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<Client>>(jsonString);
        }
        return null;
    }

    public async Task<Client> GetClientByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/client/{id}");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Client>(jsonString);
        }
        return null;
    }

    public async Task<Client> CreateClientAsync(Client client)
    {
        var response = await _httpClient.PostAsJsonAsync("api/client", client);
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Client>(jsonString);
        }
        return null;
    }

    public async Task<bool> DeleteClientByIdAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/client/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<Client> UpdateClientAsync(Client client)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/client/{client.ClientId}", client);
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Client>(jsonString);
        }
        return null;
    }

    public async Task<IEnumerable<Schedule>> GetAllSchedulesAsync()
    {
        var response = await _httpClient.GetAsync("api/schedule");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<Schedule>>(jsonString);
        }
        return null;
    }

    public async Task<Schedule> GetScheduleByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/schedule/{id}");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Schedule>(jsonString);
        }
        return null;
    }

    public async Task<Schedule> CreateScheduleAsync(Schedule schedule)
    {
        var response = await _httpClient.PostAsJsonAsync("api/schedule", schedule);
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Schedule>(jsonString);
        }
        return null;
    }

    public async Task<bool> DeleteScheduleByIdAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/schedule/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<Schedule> UpdateScheduleAsync(Schedule schedule)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/schedule/{schedule.ScheduleId}", schedule);
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Schedule>(jsonString);
        }
        return null;
    }

    public async Task<IEnumerable<Payment>> GetAllPaymentsAsync()
    {
        var response = await _httpClient.GetAsync("api/payment");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<Payment>>(jsonString);
        }
        return null;
    }

    public async Task<Payment> GetPaymentByIdAsync(int id)
    {
        var response = await _httpClient.GetAsync($"api/payment/{id}");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Payment>(jsonString);
        }
        return null;
    }

    public async Task<Payment> CreatePaymentAsync(Payment payment)
    {
        var response = await _httpClient.PostAsJsonAsync("api/payment", payment);
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Payment>(jsonString);
        }
        return null;
    }

    public async Task<bool> DeletePaymentByIdAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/payment/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<Payment> UpdatePaymentAsync(Payment payment)
    {
        var response = await _httpClient.PutAsJsonAsync($"api/payment/{payment.PaymentID}", payment);
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Payment>(jsonString);
        }
        return null;
    }

    // Tools and Vehicles methods created by Haseeb helped
    public async Task<bool> CreateToolsAsync(Tools tool)
    {
        if (tool == null)
        {
            return false;
        }

        var jsonString = JsonConvert.SerializeObject(tool);
        using var content = new StringContent(
            jsonString,
            Encoding.UTF8,
            "application/json"
            );

        using var response = await _httpClient.PostAsync(
            "api/Tool", content);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteToolAsync(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        using var response = await _httpClient.DeleteAsync(
            $"api/Tool/{id}");

        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<Tools>> GetAllToolsAsync()
    {
        using var response = await _httpClient.GetAsync("api/Tool");

        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<Tools>>(jsonString);
        }
        return new List<Tools>();
    }

    public async Task<Tools?> GetToolsByIdAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/Tool/{id}");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Tools>(jsonString);
        }
        return null;

    }

    public async Task<bool> UpdateToolAsync(int Id, Tools tool)
    {
        if (Id <= 0 || tool == null || Id != tool.ToolId)
        {
            return false;
        }

        var jsonString = JsonConvert.SerializeObject(tool);
        using var content = new StringContent(
            jsonString,
            Encoding.UTF8,
            "application/json");

        using var response = await _httpClient.PutAsync(
            $"api/Tool/{Id}", content);

        response.EnsureSuccessStatusCode();

        return true;
    }

    public async Task<Vehicle> CreateVehiclesAsync(Vehicle vehicle)
    {
        using var response =
            await _httpClient.PostAsJsonAsync("api/vehicle", vehicle);

        var jsonString =
            await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"Failed to create vehicle. " +
                $"HTTP {(int)response.StatusCode}: {jsonString}");
        }

        return JsonConvert.DeserializeObject<Vehicle>(jsonString)
            ?? throw new InvalidOperationException(
                "API returned an invalid vehicle response.");
    }

    public async Task<bool> DeleteVehicleAsync(int id)
    {
        using var response = await _httpClient.DeleteAsync($"api/vehicle/{id}");

        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<Vehicle>?> GetAllVehiclesAsync()
    {
        using var response =
            await _httpClient.GetAsync("api/vehicle");

        var jsonString =
            await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException(
                $"API error {(int)response.StatusCode}: {jsonString}");
        }

        return JsonConvert.DeserializeObject<List<Vehicle>>(jsonString)
               ?? new List<Vehicle>();
    }
    public async Task<Vehicle?> GetVehiclesByIdAsync(int Id)
    {
        using var response =
            await _httpClient.GetAsync($"api/vehicle/{Id}");

        if (response.StatusCode ==
            System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var jsonString =
            await response.Content.ReadAsStringAsync();

        return JsonConvert.DeserializeObject<Vehicle>(jsonString);
    }

    public async Task<Vehicle> UpdateVehicleAsync(Vehicle vehicle)
    {
        if (vehicle == null)
        {
            throw new ArgumentNullException(nameof(vehicle));
        }

        if (vehicle.VehicleId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(vehicle.VehicleId));
        }

        using var response = await _httpClient.PutAsJsonAsync(
            $"api/vehicle/{vehicle.VehicleId}", vehicle);

        response.EnsureSuccessStatusCode();

        var jsonString =
            await response.Content.ReadAsStringAsync();

        return JsonConvert.DeserializeObject<Vehicle>(jsonString)
            ?? throw new InvalidOperationException(
                "The API returned invalid vehicle information.");
    }

    // Field Report, Material, and Warehouse API Service by Nabeel
    public async Task<IEnumerable<FieldReport>> GetReportAsync()
    {
        var response = await _httpClient.GetAsync("api/fieldreport");
        if(response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<FieldReport>>(jsonString);
        }
        return new List<FieldReport>();
    }

    public async Task<FieldReport?> GetReportByIdAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/fieldreport/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonConvert.DeserializeObject<FieldReport>(json);
    }

    public async Task<FieldReport?> AddNewReportAsync(FieldReport fieldReport)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            "api/fieldreport", fieldReport);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<FieldReport>();
    }

    public async Task<bool> UpdateReportAsync(FieldReport report)
    {
        if (report == null || report.ReportID <= 0)
            return false;

        using var response = await _httpClient.PutAsJsonAsync(
            $"api/fieldreport/{report.ReportID}", report);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteReportAsync(int id)
    {
        if (id <= 0)
            return false;

        using var response = await _httpClient.DeleteAsync(
            $"api/fieldreport/{id}");

        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<Material>> GetMaterialsAsync()
    {
        var response = await _httpClient.GetAsync("api/material");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<Material>>(jsonString);
        }
        return new List<Material>();
    }

    public async Task<Material?> GetMaterialByIdAsync(int id)
    {
        using var response = await _httpClient.GetAsync($"api/material/{id}");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Material>();
    }

    public async Task<Material?> CreateMaterialAsync(Material material)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/material", material);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<Material>();
    }

    public async Task<bool> EditMaterialAsync(Material material)
    {
        if (material == null || material.MaterialID <= 0)
            return false;

        using var response = await _httpClient.PutAsJsonAsync(
            $"api/material/{material.MaterialID}", material);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteMaterialAsync(Material material)
    {
        if (material.MaterialID <= 0)
        {
            return false;
        }

        using var response = await _httpClient.DeleteAsync(
            $"api/material/{material.MaterialID}"
            );

        return response.IsSuccessStatusCode;
    }
}