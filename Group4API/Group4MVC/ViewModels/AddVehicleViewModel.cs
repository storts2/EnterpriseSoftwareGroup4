using System.ComponentModel.DataAnnotations;

namespace Group4MVC.ViewModels
{
    public class AddVehicleViewModel
    {
        [Required(ErrorMessage = "Vehicle make is required.")]
        public string? Make { get; set; }

        [Required(ErrorMessage = "Model name for the vehicle is needed.")]
        public string? Model { get; set; }

        [Required(ErrorMessage = "Year of the vehicle is required.")]
        [Range(1886, 2100,
            ErrorMessage = "A valid manufacturing year is needed.")]
        public int? Year { get; set; }
    }
}
