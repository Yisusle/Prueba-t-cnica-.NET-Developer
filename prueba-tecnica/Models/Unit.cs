using prueba_tecnica.Enums;

namespace prueba_tecnica.Models;

public class Unit
{
    public int Id { get; set; }

    public int PropertyId { get; set; }

    public int Number { get; set; }

    public int Floor { get; set; }

    public UnitType Type { get; set; }

    public Property Property { get; set; } = null!;

    public ICollection<Lease> Leases { get; set; } = new List<Lease>();

    public ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } =
        new List<MaintenanceRequest>();
}