using System.ComponentModel.DataAnnotations;

namespace Group4API.Models;

// Made by Matthew
public class Employee
{
    [Key]
    public int EmployeeId { get; set; }

    [Required (ErrorMessage = "Employee name is required")]
    public string? EmployeeName { get; set; }

    [Required(ErrorMessage = "Employee role is required")]
    public string? Role { get; set; }
}
