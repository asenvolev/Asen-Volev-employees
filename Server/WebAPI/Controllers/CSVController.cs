using Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CSVController : Controller
    {
        private readonly IParserService parser;
        private readonly IAggregatorService aggregator;
        public CSVController(IParserService parser, IAggregatorService aggregator)
        {
            this.parser = parser;
            this.aggregator = aggregator;
        }


        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("No file uploaded");
            }

            var extension = Path.GetExtension(file.FileName);
            if (!string.Equals(extension, ".csv"))
            {
                return BadRequest("Expected a .csv file");
            }

            try
            {
                List<EmployeeProject> employeeProjects;
                using (var stream = file.OpenReadStream())
                {
                    employeeProjects = await this.parser.ParseEmployeesFromCSV(stream);
                }

                var pairWorkedTheMostTogether = this.aggregator.AggregateEmployeesTimeTogether(employeeProjects);

                return Ok(pairWorkedTheMostTogether);

            }
            catch (Exception err)
            {
                return BadRequest($"Invalid CSV Format: {err.Message}");
            }


        }
    }
}
