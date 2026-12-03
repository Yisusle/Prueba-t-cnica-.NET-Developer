
using Microsoft.EntityFrameworkCore;
using prueba_tecnica.Enums;
using prueba_tecnica.Models;

namespace prueba_tecnica.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        // Check if properties already exist
        if (await context.Properties.AnyAsync())
            return;

        // Property configurations
        var propertyConfigurations = new[]
        {
            new
            {
                Name = "Torre Central",
                Address = "Av. Vallarta 1200",
                City = "Guadalajara",
                Departments = 8,
                Commercial = 2
            },
            new
            {
                Name = "Residencial del Parque",
                Address = "Av. Mariano Otero 2500",
                City = "Guadalajara",
                Departments = 10,
                Commercial = 0
            },
            new
            {
                Name = "Plaza Comercial Norte",
                Address = "Av. Patria 800",
                City = "Zapopan",
                Departments = 2,
                Commercial = 8
            }
        };

        // Create properties
        var properties = propertyConfigurations
            .Select(configuration => new Property
            {
                Name = configuration.Name,
                Address = configuration.Address,
                City = configuration.City
            })
            .ToList();

        await context.Properties.AddRangeAsync(properties);
        await context.SaveChangesAsync();

        // Create units based on each property's configuration
        var units = new List<Unit>();

        for (int propertyIndex = 0;
             propertyIndex < properties.Count;
             propertyIndex++)
        {
            var property = properties[propertyIndex];
            var configuration = propertyConfigurations[propertyIndex];

            int unitNumber = 1;

            for (int i = 0; i < configuration.Departments; i++)
            {
                units.Add(new Unit
                {
                    PropertyId = property.Id,
                    Number = unitNumber++,
                    Floor = (i / 3) + 1,
                    Type = UnitType.Department
                });
            }

            for (int i = 0; i < configuration.Commercial; i++)
            {
                units.Add(new Unit
                {
                    PropertyId = property.Id,
                    Number = unitNumber++,
                    Floor = 1,
                    Type = UnitType.Commercial
                });
            }
        }

        await context.Units.AddRangeAsync(units);
        await context.SaveChangesAsync();

        // Create tenants
        const int tenantCount = 20;
        var tenants = Enumerable.Range(1, tenantCount)
            .Select(i => new Tenant
            {
                FullName = $"Tenant {i}",
                Email = $"tenant{i}@gmail.com",
                Phone = $"331000{i:D4}"
            })
            .ToList();

        await context.Tenants.AddRangeAsync(tenants);
        await context.SaveChangesAsync();

        // Create leases
        var leases = new List<Lease>();
        var today = DateOnly.FromDateTime(DateTime.Now);

        for (int i = 0; i < tenants.Count; i++)
        {
            bool isActive = i < 12;

            leases.Add(new Lease
            {
                UnitId = units[i].Id,
                TenantId = tenants[i].Id,
                StartDate = isActive
                    ? today.AddMonths(-6)
                    : today.AddMonths(-16),
                EndDate = isActive
                    ? null
                    : today.AddMonths(-6),
                MonthlyRent = 8000 + (i * 500)
            });
        }

        await context.Leases.AddRangeAsync(leases);
        await context.SaveChangesAsync();

        // Create technicians
        var technicians = new List<Technician>
        {
            new()
            {
                FullName = "Carlos Ramirez",
                Specialty = TechnicianSpecialty.Plumbing,
                IsActive = true
            },
            new()
            {
                FullName = "Luis Hernandez",
                Specialty = TechnicianSpecialty.Electrical,
                IsActive = true
            },
            new()
            {
                FullName = "Miguel Torres",
                Specialty = TechnicianSpecialty.General,
                IsActive = true
            },
            new()
            {
                FullName = "Jorge Mendoza",
                Specialty = TechnicianSpecialty.Plumbing,
                IsActive = true
            },
            new()
            {
                FullName = "Andres Castillo",
                Specialty = TechnicianSpecialty.Electrical,
                IsActive = false
            }
        };

        await context.Technicians.AddRangeAsync(technicians);
        await context.SaveChangesAsync();

        // Create maintenance requests
        var activeLeases = await context.Leases
            .Include(l => l.Unit)
            .Where(l => l.EndDate == null || l.EndDate >= today)
            .ToListAsync();

        var activeTechnicians = technicians
            .Where(t => t.IsActive)
            .ToList();

        var requestConfigurations = new[]
        {
            new { Status = RequestStatus.Open, Count = 20 },
            new { Status = RequestStatus.Assigned, Count = 20 },
            new { Status = RequestStatus.InProgress, Count = 20 },
            new { Status = RequestStatus.Closed, Count = 30 },
            new { Status = RequestStatus.Cancelled, Count = 10 }
        };

        var priorities = new[]
        {
            Priority.Low,
            Priority.Medium,
            Priority.High,
            Priority.Urgent
        };

        var categories = new[]
        {
            "Plomeria",
            "Electricidad",
            "General"
        };

        var maintenanceRequests = new List<MaintenanceRequest>();

        int requestNumber = 0;

        foreach (var configuration in requestConfigurations)
        {
            for (int i = 0; i < configuration.Count; i++)
            {
                var lease = activeLeases[requestNumber % activeLeases.Count];

                var status = configuration.Status;

                var createdAt = DateTime.Now
                    .AddDays(-((requestNumber * 7) % 180))
                    .AddHours(-(requestNumber % 12));

                Technician? assignedTechnician = null;

                if (status != RequestStatus.Open &&
                    status != RequestStatus.Cancelled)
                {
                    assignedTechnician =
                        activeTechnicians[requestNumber % activeTechnicians.Count];
                }

                DateTime? closedAt = status == RequestStatus.Closed
                    ? createdAt.AddDays(1 + (requestNumber % 10))
                    : null;

                maintenanceRequests.Add(new MaintenanceRequest
                {
                    UnitId = lease.UnitId,
                    ReportedByTenantId = lease.TenantId,
                    AssignedTechnicianId = assignedTechnician?.Id,
                    Category = categories[requestNumber % categories.Length],
                    Priority = priorities[requestNumber % priorities.Length],
                    Status = status,
                    Description = $"Solicitud de mantenimiento #{requestNumber + 1}",
                    CreatedAt = createdAt,
                    ClosedAt = closedAt
                });

                requestNumber++;
            }
        }

        await context.MaintenanceRequests.AddRangeAsync(maintenanceRequests);
        await context.SaveChangesAsync();


        // Create maintenance visits
        var visits = new List<Visit>();

        for (int i = 0; i < maintenanceRequests.Count; i++)
        {
            var request = maintenanceRequests[i];

            if (request.Status != RequestStatus.InProgress &&
                request.Status != RequestStatus.Closed)
            {
                continue;
            }

            int technicianId = request.AssignedTechnicianId
                ?? throw new InvalidOperationException(
                    "Una solicitud con visitas debe tener un técnico asignado.");

            int visitCount = request.Status == RequestStatus.Closed
                ? 1 + (i % 3)
                : 1;

            for (int j = 0; j < visitCount; j++)
            {
                DateTime visitDate;

                if (request.Status == RequestStatus.Closed)
                {
                    // Distribute visits between creation and closure.
                    double totalHours = (request.ClosedAt!.Value -
                                        request.CreatedAt).TotalHours;

                    double offsetHours = totalHours * (j + 1) / (visitCount + 1);

                    visitDate = request.CreatedAt.AddHours(offsetHours);
                }
                else
                {
                    // In-progress requests receive a visit after creation.
                    visitDate = request.CreatedAt.AddHours(4);
                }

                visits.Add(new Visit
                {
                    MaintenanceRequestId = request.Id,
                    TechnicianId = technicianId,
                    VisitDate = visitDate,
                    Notes = $"Visita de mantenimiento #{j + 1}",
                    Cost = 500 + (i * 25) + (j * 150)
                });
            }
        }

        await context.Visits.AddRangeAsync(visits);
        await context.SaveChangesAsync();

    }
}
