namespace prueba_tecnica.DTOs;

public class VisitResponseDto
{
    public int Id { get; set; }
    public int MaintenanceRequestId { get; set; }
    public int TechnicianId { get; set; }
    public DateTime VisitDate { get; set; }
    public string Notes { get; set; } = string.Empty;
    public decimal Cost { get; set; }
}