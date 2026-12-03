
using Microsoft.AspNetCore.Mvc;
using prueba_tecnica.Services;

namespace prueba_tecnica.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly ReportService _service;

    public ReportsController(ReportService service)
    {
        _service = service;
    }

    // GET: api/reports/properties-summary
    [HttpGet("properties-summary")]
    public async Task<IActionResult> GetPropertiesSummary(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to)
    {
        try
        {
            var result = await _service.GetPropertiesSummaryAsync(from, to);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/reports/technicians-workload
    [HttpGet("technicians-workload")]
    public async Task<IActionResult> GetTechniciansWorkload()
    {
        var result = await _service.GetTechniciansWorkloadAsync();
        return Ok(result);
    }
}
