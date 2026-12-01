using Group4API.Models;

namespace Group4MVC.ViewModels;

// Made by Matthew
public class CreateJobViewModel
{
    public Job Job { get; set; } = new Job();

    public IEnumerable<Material> Materials { get; set; } = new List<Material>();
    public IEnumerable<Tools> Tools { get; set; } = new List<Tools>();
    public IEnumerable<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    public IEnumerable<Client> Clients { get; set; } = new List<Client>();

    public List<int> SelectedMaterialIds { get; set; } = new List<int>();
    public List<int> SelectedToolIds { get; set; } = new List<int>();
    public List<int> SelectedVehicleIds { get; set; } = new List<int>();
}
