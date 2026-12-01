// Made by Nabeel

using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Group4API.Models
{
    public class FieldReport
    {
        [Key]
        public int ReportID { get; set; }

        public DateOnly Date { get; set; }

        public bool Arrived { get; set; }

        public bool QuotaComplete { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Enter a valid employee ID.")]
        public Employee EmployeeID { get; set; }

        [JsonIgnore]
        public Employee? Employee { get; set; }
    }
}
