using prueba_tecnica.Enums;

namespace prueba_tecnica.DTOs;

public class TenantHistoryResponseDto
{
    public int TenantId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    public List<TenantLeaseHistoryDto> Leases { get; set; } = new();

    public List<TenantMaintenanceHistoryDto> MaintenanceRequests { get; set; } = new();
}

public class TenantLeaseHistoryDto
{
    public int LeaseId { get; set; }
    public int UnitNumber { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public decimal MonthlyRent { get; set; }
}

public class TenantMaintenanceHistoryDto
{
    public int Id { get; set; }
    public int UnitNumber { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public Priority Priority { get; set; }
    public RequestStatus Status { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public decimal TotalVisitCost { get; set; }
}
