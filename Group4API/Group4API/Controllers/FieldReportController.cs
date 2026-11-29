// Made By Nabeel

using Group4API.Models;
using Group4API.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Group4API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FieldReportController : ControllerBase
    {
        private readonly IFieldReportRepo _repo;

        public FieldReportController(IFieldReportRepo repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IEnumerable<FieldReport> GetReports()
        {
            return _repo.GetReport();
        }

        [HttpGet("{id}")]
        public ActionResult<FieldReport> GetById(int id) 
        {
            var report = _repo.GetReportById(id);
            if (report != null)
            {
                return Ok(report);
            }
            return NotFound();
        }

        [HttpPost]
        public ActionResult<FieldReport> Post([FromBody] FieldReport report)
        {
            var newReport = _repo.AddNewReport(report);

            return CreatedAtAction(nameof(GetById), new { id = newReport.EmployeeID }, newReport);
        }
    }
}
