using prueba_tecnica.Enums;

namespace prueba_tecnica.DTOs;

public class MaintenanceRequestResponseDto
{
    public int Id { get; set; }
    public int UnitId { get; set; }
    public int ReportedByTenantId { get; set; }
    public string Category { get; set; } = string.Empty;
    public Priority Priority { get; set; }
    public RequestStatus Status { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}