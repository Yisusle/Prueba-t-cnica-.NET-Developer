
using prueba_tecnica.Enums;

namespace prueba_tecnica.Models;

public class MaintenanceRequest
{
    public int Id { get; set; }

    public int UnitId { get; set; }

    public int ReportedByTenantId { get; set; }

    public int? AssignedTechnicianId { get; set; }

    public string Category { get; set; } = string.Empty;

    public Priority Priority { get; set; }

    public RequestStatus Status { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public Unit Unit { get; set; } = null!;

    public Tenant ReportedByTenant { get; set; } = null!;

    public Technician? AssignedTechnician { get; set; }

    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
}
