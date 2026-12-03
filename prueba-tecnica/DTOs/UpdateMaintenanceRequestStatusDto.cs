using System.ComponentModel.DataAnnotations;
using prueba_tecnica.Enums;

namespace prueba_tecnica.DTOs;

public class UpdateMaintenanceRequestStatusDto
{
    [EnumDataType(typeof(RequestStatus))]
    public RequestStatus Status { get; set; }

    public int? TechnicianId { get; set; }
}