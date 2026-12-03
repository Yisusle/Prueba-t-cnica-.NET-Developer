
using Microsoft.AspNetCore.Mvc;
using prueba_tecnica.Services;

namespace prueba_tecnica.Controllers;

[ApiController]
[Route("api/properties")]
public class PropertiesController : ControllerBase
{
    private readonly PropertyService _service;

    public PropertiesController(PropertyService service)
    {
        _service = service;
    }

    [HttpGet("{id:int}/units")]
    public async Task<IActionResult> GetUnits(int id)
    {
        try
        {
            var result = await _service.GetUnitsAsync(id);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
