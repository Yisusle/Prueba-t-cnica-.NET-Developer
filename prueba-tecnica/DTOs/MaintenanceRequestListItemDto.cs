using prueba_tecnica.Enums;

namespace prueba_tecnica.DTOs;

public class MaintenanceRequestListItemDto
{
    public int Id { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public int UnitNumber { get; set; }
    public string TenantName { get; set; } = string.Empty;
    public string? TechnicianName { get; set; }
    public string Category { get; set; } = string.Empty;
    public Priority Priority { get; set; }
    public RequestStatus Status { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
