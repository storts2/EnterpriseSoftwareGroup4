using Group4API.Models;

namespace Group4MVC.ViewModels;

// Made by Matthew
public class DisplayJobsViewModel
{
    public Job Job { get; set; } = new Job();

    public string ClientName { get; set; }
    
    public List<string> Materials { get; set; } = new List<string>();
    public List<string> Vehicles { get; set; } = new List<string>();
    public List<string> Tools { get; set; } = new List<string>();
}
