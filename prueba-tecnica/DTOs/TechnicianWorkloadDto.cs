namespace prueba_tecnica.DTOs;

public class TechnicianWorkloadDto
{
    public int TechnicianId { get; set; }
    public string TechnicianName { get; set; } = string.Empty;
    public int ActiveRequests { get; set; }
    public int VisitsLastMonth { get; set; }
    public decimal TotalCost { get; set; }
}
