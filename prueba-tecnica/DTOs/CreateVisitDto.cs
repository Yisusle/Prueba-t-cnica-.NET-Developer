using System.ComponentModel.DataAnnotations;

namespace prueba_tecnica.DTOs;

public class CreateVisitDto
{
    [Required]
    public int TechnicianId { get; set; }

    [Required]
    [StringLength(1000, MinimumLength = 3)]
    public string Notes { get; set; } = string.Empty;

    [Range(0, 999999999)]
    public decimal Cost { get; set; }
}