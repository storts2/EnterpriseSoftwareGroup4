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
        private readonly IEmployeeRepo _employees;

        public FieldReportController(IFieldReportRepo repo, IEmployeeRepo employees)
        {
            _repo = repo;
            _employees = employees;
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
            if (_employees.GetEmployeeById(report.EmployeeId) == null)
                return BadRequest("The employee ID does not exist.");

            var savedReport = _repo.AddNewReport(report);

            return CreatedAtAction(
                nameof(GetById),
                new { id = savedReport.ReportID },
                savedReport);
        }

        [HttpPut("{id:int}")]
        public IActionResult UpdateReport(int id, [FromBody] FieldReport report)
        {
            if (id <= 0 || id != report.ReportID)
                return BadRequest("The URL ID must match the report ID.");

            if (_employees.GetEmployeeById(report.EmployeeId) == null)
                return BadRequest("The selected employee does not exist.");

            if (!_repo.UpdateReport(report))
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteReport(int id)
        {
            if (id <= 0)
                return BadRequest("The report ID must be greater than zero.");

            if (!_repo.DeleteReport(id))
                return NotFound();

            return NoContent();
        }
    }
}
