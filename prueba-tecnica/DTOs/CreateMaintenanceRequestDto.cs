using System.ComponentModel.DataAnnotations;
using prueba_tecnica.Enums;

namespace prueba_tecnica.DTOs;

public class CreateMaintenanceRequestDto
{
    [Required]
    public int UnitId { get; set; }

    [Required]
    public int ReportedByTenantId { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Category { get; set; } = string.Empty;

    [EnumDataType(typeof(Priority))]
    public Priority Priority { get; set; }

    [Required]
    [StringLength(1000, MinimumLength = 5)]
    public string Description { get; set; } = string.Empty;
}