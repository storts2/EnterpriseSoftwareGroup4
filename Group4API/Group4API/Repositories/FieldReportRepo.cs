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

        public bool UpdateReport(FieldReport report)
        {
            var existingReport = _context.FieldReport.Find(report.ReportID);

            if (existingReport == null)
                return false;

            existingReport.Date = report.Date;
            existingReport.Arrived = report.Arrived;
            existingReport.QuotaComplete = report.QuotaComplete;
            existingReport.EmployeeId = report.EmployeeId;

            _context.SaveChanges();
            return true;
        }

        public bool DeleteReport(int id)
        {
            var report = _context.FieldReport.Find(id);

            if (report == null)
                return false;

            _context.FieldReport.Remove(report);
            _context.SaveChanges();
            return true;
        }
    }
}
