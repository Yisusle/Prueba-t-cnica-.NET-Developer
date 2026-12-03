namespace prueba_tecnica.DTOs;

public class PropertyUnitResponseDto
{
    public int Id { get; set; }
    public int Number { get; set; }
    public int Floor { get; set; }
    public int Type { get; set; }
    public TenantSummaryDto? Tenant { get; set; }
}

public class TenantSummaryDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
