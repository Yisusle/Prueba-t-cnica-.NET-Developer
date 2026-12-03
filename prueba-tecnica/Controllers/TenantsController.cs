using Microsoft.AspNetCore.Mvc;
using prueba_tecnica.Services;

namespace prueba_tecnica.Controllers;

[ApiController]
[Route("api/tenants")]
public class TenantsController : ControllerBase
{
    private readonly TenantService _service;

    public TenantsController(TenantService service)
    {
        _service = service;
    }

    // GET: api/tenants/{id}/history
    [HttpGet("{id:int}/history")]
    public async Task<IActionResult> GetHistory(int id)
    {
        try
        {
            var result = await _service.GetHistoryAsync(id);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
