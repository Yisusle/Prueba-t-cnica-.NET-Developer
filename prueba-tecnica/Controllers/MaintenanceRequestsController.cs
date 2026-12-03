using Microsoft.AspNetCore.Mvc;
using prueba_tecnica.DTOs;
using prueba_tecnica.Exceptions;
using prueba_tecnica.Services;
using prueba_tecnica.Enums;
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
    //POST: api/maintenance-requests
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
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    //POST: api/maintenance-requests/{id}/visits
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
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    // PATCH: api/maintenance-requests/{id}/status
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateMaintenanceRequestStatusDto dto)
    {
        try
        {
            var result = await _service.UpdateStatusAsync(id, dto);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ConflictException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }


    // GET: api/maintenance-requests
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] RequestStatus? status = null,
        [FromQuery] Priority? priority = null,
        [FromQuery] int? propertyId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        try
        {
            var result = await _service.GetAllAsync(
                page,
                pageSize,
                status,
                priority,
                propertyId,
                from,
                to);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

}