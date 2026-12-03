using prueba_tecnica.Enums;

namespace prueba_tecnica.Models;

public class Technician
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public TechnicianSpecialty Specialty { get; set; }

    public bool IsActive { get; set; }

    public ICollection<MaintenanceRequest> AssignedRequests { get; set; } =
        new List<MaintenanceRequest>();

    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
}
