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

    // client, payment, and schedule methods - Johny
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

    // Tools and Vehicles methods created by Haseeb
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
        if (Id <= 0 || tool == null)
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

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> CreateVehiclesAsync(Vehicle vehicle)
    {
        if (vehicle == null)
        {
            return false;
        }

        var jsonString = JsonConvert.SerializeObject(vehicle);
        using var content = new StringContent(
            jsonString,
            Encoding.UTF8,
            "application/json"
            );

        using var response = await _httpClient.PostAsync("api/vehicle", content);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteVehicleAsync(int id)
    {
        if (id <= 0)
        {
            return false;
        }

        using var response = await _httpClient.DeleteAsync(
            $"api/vehicle/{id}"
            );

        return response.IsSuccessStatusCode;
    }

    public async Task<IEnumerable<Vehicle>?> GetAllVehiclesAsync()
    {
        using var response = await _httpClient.GetAsync("api/vehicle");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<IEnumerable<Vehicle>>(jsonString)
                ?? new List<Vehicle>();
        }

        return new List<Vehicle>();
    }

    public async Task<Vehicle?> GetVehiclesByIdAsync(int Id)
    {
        if (Id <= 0)
        {
            return null;
        }

        using var response = await _httpClient.GetAsync($"api/vehicle/{Id}");
        if (response.IsSuccessStatusCode)
        {
            var jsonString = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<Vehicle>(jsonString);
        }
        return null;
    }

    public async Task<bool> UpdateVehicleAsync(int Id, Vehicle vehicle)
    {
        if (Id <= 0 || vehicle == null)
        {
            return false;
        }

        var jsonString = JsonConvert.SerializeObject(vehicle);
        using var content = new StringContent(
            jsonString,
            Encoding.UTF8,
            "application/json");

        using var response = await _httpClient.PutAsync(
            $"api/vehicle/{Id}", content);

        return response.IsSuccessStatusCode;
    }
}