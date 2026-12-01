//Made by Haseeb
using Group4API.Models;

namespace Group4API.Repositories
{
    public interface IToolRepo
    {
        IEnumerable<Tools> GetAllTools();
        Tools GetToolById(int Id);
        Tools AddTool(Tools tool);
        Tools UpdateTool(int Id, Tools tool);
        void DeleteTool(int Id);
    }
}
