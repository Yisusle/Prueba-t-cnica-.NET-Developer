using Microsoft.AspNetCore.Mvc;
using prueba_tecnica.DTOs;
using prueba_tecnica.Services;

namespace prueba_tecnica.Controllers;

[ApiController]
[Route("api/maintenance-requests")]
public class MaintenanceRequestsController : ControllerBase
{
    private readonly MaintenanceRequestService _service;

    public MaintenanceRequestsController(MaintenanceRequestService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateMaintenanceRequestDto dto)
    {
        try
        {
            var result = await _service.CreateAsync(dto);

            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{id:int}/visits")]
    public async Task<IActionResult> CreateVisit(
        int id,
        [FromBody] CreateVisitDto dto)
    {
        try
        {
            var result = await _service.CreateVisitAsync(id, dto);

            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}