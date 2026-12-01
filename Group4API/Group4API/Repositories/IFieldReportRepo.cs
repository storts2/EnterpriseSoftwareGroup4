// Made By Nabeel

using Group4API.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Group4API.Repositories
{
    public interface IFieldReportRepo
    {
        IEnumerable<FieldReport> GetReport();

        FieldReport GetReportById(int id);

        FieldReport AddNewReport(FieldReport report);

        bool UpdateReport(FieldReport report);

        bool DeleteReport(int id);

    }
}
