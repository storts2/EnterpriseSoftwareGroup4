// Made by Haseeb
using System.ComponentModel.DataAnnotations;

namespace Group4API.Models
{
    public class Vehicle
    {
        [Key]
        public int VehicleId { get; set; }
        [Required(ErrorMessage = "Vehicle name is required.")]
        public string? Make { get; set; } = string.Empty;
        [Required(ErrorMessage = "Vehicle model is required.")]
        public string? Model { get; set; } = string.Empty;
        [Range(1886, 2100, 
            ErrorMessage = "Provide a valid car manufacturing year.")]
        public int Year { get; set; }       
    }
}
