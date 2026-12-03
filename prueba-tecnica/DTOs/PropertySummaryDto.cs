namespace prueba_tecnica.DTOs;

public class PropertySummaryDto
{
    public int PropertyId { get; set; }
    public string PropertyName { get; set; } = string.Empty;
    public int OpenRequests { get; set; }
    public int ClosedRequests { get; set; }
    public double AverageResolutionHours { get; set; }
    public decimal TotalVisitCost { get; set; }
}
