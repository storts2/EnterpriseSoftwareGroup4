using System.ComponentModel.DataAnnotations;

namespace Group4MVC.ViewModels
{
    public class AddToolViewModel
    {
        [Required(ErrorMessage = "Tool name is required.")]
        [StringLength(100,
            ErrorMessage = "Tool name cannot exceed 100 characters.")]
        public string? Name { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public string? Category { get; set; }

        [Required(ErrorMessage = "Brand is required.")]
        public string? Brand { get; set; }

        [Required(ErrorMessage = "Quantity is required.")]
        [Range(0, int.MaxValue,
            ErrorMessage = "Quantity cannot be negative.")]
        public int? Quantity { get; set; }
    }
}
