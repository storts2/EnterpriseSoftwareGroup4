// Made By Nabeel

using Group4API.DataAccessLayer;
using Group4API.Models;
using System.Runtime.InteropServices.JavaScript;

namespace Group4API.Repositories
{
    public class FieldReportRepo : IFieldReportRepo
    {
        private readonly JobManagementDbContext _context;

        public FieldReportRepo(JobManagementDbContext context)
        {
            _context = context;
        }

        public FieldReport AddNewReport(FieldReport report)
        {
            _context.FieldReport.Add(report);
            _context.SaveChanges();

            return report;
        }

        public IEnumerable<FieldReport> GetReport()
        {
            return _context.FieldReport;
        }

        public FieldReport GetReportById(int id)
        {
            return _context.FieldReport.FirstOrDefault(f => f.ReportID == id);
        }
    }
}
