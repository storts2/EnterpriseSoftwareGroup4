using Group4API.Models;
using Newtonsoft.Json;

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
}
