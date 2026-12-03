using Microsoft.EntityFrameworkCore;
using prueba_tecnica.Data;
using prueba_tecnica.DTOs;
using prueba_tecnica.Enums;
using prueba_tecnica.Models;

namespace prueba_tecnica.Services;

public class MaintenanceRequestService
{
    private readonly AppDbContext _context;

    public MaintenanceRequestService(AppDbContext context)
    {
        _context = context;
    }

    
public async Task<MaintenanceRequestResponseDto> CreateAsync(
    CreateMaintenanceRequestDto dto)
{
    // Verify that the unit exists.
    bool unitExists = await _context.Units
        .AnyAsync(u => u.Id == dto.UnitId);

    if (!unitExists)
    {
        throw new KeyNotFoundException(
            "La unidad especificada no existe.");
    }

    var today = DateOnly.FromDateTime(DateTime.Now);

    // Check that the unit does not have multiple active leases.
    int activeLeaseCount = await _context.Leases
        .CountAsync(l =>
            l.UnitId == dto.UnitId &&
            l.StartDate <= today &&
            (l.EndDate == null || l.EndDate >= today));

    if (activeLeaseCount > 1)
    {
        throw new InvalidOperationException(
            "La unidad tiene más de un contrato vigente. No se puede registrar la solicitud.");
    }

    // Check whether the tenant has an active lease for the unit.
    bool hasActiveLease = await _context.Leases
        .AnyAsync(l =>
            l.UnitId == dto.UnitId &&
            l.TenantId == dto.ReportedByTenantId &&
            l.StartDate <= today &&
            (l.EndDate == null || l.EndDate >= today));

    if (!hasActiveLease)
    {
        throw new InvalidOperationException(
            "El inquilino no tiene un contrato activo para esta unidad.");
    }

    // Create the maintenance request.
    var request = new MaintenanceRequest
    {
        UnitId = dto.UnitId,
        ReportedByTenantId = dto.ReportedByTenantId,
        Category = dto.Category.Trim(),
        Priority = dto.Priority,
        Status = RequestStatus.Open,
        Description = dto.Description.Trim(),
        CreatedAt = DateTime.Now
    };

    await _context.MaintenanceRequests.AddAsync(request);
    await _context.SaveChangesAsync();

    // Return the response DTO.
    return new MaintenanceRequestResponseDto
    {
        Id = request.Id,
        UnitId = request.UnitId,
        ReportedByTenantId = request.ReportedByTenantId,
        Category = request.Category,
        Priority = request.Priority,
        Status = request.Status,
        Description = request.Description,
        CreatedAt = request.CreatedAt
    };
}

    public async Task<VisitResponseDto> CreateVisitAsync(
    int maintenanceRequestId,
    CreateVisitDto dto)
{
    // Buscar la solicitud.
    var request = await _context.MaintenanceRequests
        .FirstOrDefaultAsync(r => r.Id == maintenanceRequestId);

    if (request == null)
    {
        throw new KeyNotFoundException(
            "La solicitud de mantenimiento no existe.");
    }

    // Verificar que la solicitud permita registrar visitas.
    if (request.Status != RequestStatus.Assigned &&
        request.Status != RequestStatus.InProgress)
    {
        throw new InvalidOperationException(
            "Solo se pueden registrar visitas en solicitudes asignadas o en progreso.");
    }

    // Buscar al técnico.
    var technician = await _context.Technicians
        .FirstOrDefaultAsync(t => t.Id == dto.TechnicianId);

    if (technician == null)
    {
        throw new KeyNotFoundException(
            "El técnico especificado no existe.");
    }

    if (!technician.IsActive)
    {
        throw new InvalidOperationException(
            "No se pueden asignar visitas a un técnico inactivo.");
    }

    // Crear la visita.
    var visit = new Visit
    {
        MaintenanceRequestId = maintenanceRequestId,
        TechnicianId = dto.TechnicianId,
        VisitDate = DateTime.Now,
        Notes = dto.Notes.Trim(),
        Cost = dto.Cost
    };

    await _context.Visits.AddAsync(visit);
    await _context.SaveChangesAsync();

    // Devolver la visita creada.
    return new VisitResponseDto
    {
        Id = visit.Id,
        MaintenanceRequestId = visit.MaintenanceRequestId,
        TechnicianId = visit.TechnicianId,
        VisitDate = visit.VisitDate,
        Notes = visit.Notes,
        Cost = visit.Cost
    };
}

public async Task<MaintenanceRequestResponseDto> UpdateStatusAsync(
    int maintenanceRequestId,
    UpdateMaintenanceRequestStatusDto dto)
{
    // Buscar la solicitud.
    var request = await _context.MaintenanceRequests
        .FirstOrDefaultAsync(r => r.Id == maintenanceRequestId);

    if (request == null)
    {
        throw new KeyNotFoundException(
            "La solicitud de mantenimiento no existe.");
    }

    bool validTransition = (request.Status, dto.Status) switch
    {
        (RequestStatus.Open, RequestStatus.Assigned) => true,
        (RequestStatus.Open, RequestStatus.Cancelled) => true,
        (RequestStatus.Assigned, RequestStatus.InProgress) => true,
        (RequestStatus.Assigned, RequestStatus.Cancelled) => true,
        (RequestStatus.InProgress, RequestStatus.Closed) => true,
        _ => false
    };

    if (!validTransition)
    {
        throw new InvalidOperationException(
            "La transición de estado solicitada no está permitida.");
    }

    if (dto.Status == RequestStatus.Assigned)
    {
        if (!dto.TechnicianId.HasValue)
        {
            throw new InvalidOperationException(
                "Debe especificar un técnico para asignar la solicitud.");
        }

        var technician = await _context.Technicians
            .FirstOrDefaultAsync(t => t.Id == dto.TechnicianId.Value);

        if (technician == null)
        {
            throw new KeyNotFoundException(
                "El técnico especificado no existe.");
        }

        if (!technician.IsActive)
        {
            throw new InvalidOperationException(
                "No se puede asignar una solicitud a un técnico inactivo.");
        }

        request.AssignedTechnicianId = technician.Id;
    }
    else if (dto.TechnicianId.HasValue)
    {
        throw new InvalidOperationException(
            "Solo debe especificar un técnico al asignar una solicitud.");
    }


    if (dto.Status == RequestStatus.Closed)
    {
        bool hasVisits = await _context.Visits
            .AnyAsync(v => v.MaintenanceRequestId == maintenanceRequestId);

        if (!hasVisits)
        {
            throw new InvalidOperationException(
                "No se puede cerrar una solicitud sin registrar al menos una visita.");
        }

        request.ClosedAt = DateTime.Now;
    }

    // Actualizar el estado.
    request.Status = dto.Status;

    await _context.SaveChangesAsync();

    return new MaintenanceRequestResponseDto
    {
        Id = request.Id,
        UnitId = request.UnitId,
        ReportedByTenantId = request.ReportedByTenantId,
        Category = request.Category,
        Priority = request.Priority,
        Status = request.Status,
        Description = request.Description,
        CreatedAt = request.CreatedAt
    };
}


public async Task<PagedResponseDto<MaintenanceRequestListItemDto>> GetAllAsync(
    int page,
    int pageSize,
    RequestStatus? status,
    Priority? priority,
    int? propertyId,
    DateTime? from,
    DateTime? to)
{
    if (page < 1 || pageSize < 1 || pageSize > 100)
    {
        throw new InvalidOperationException(
            "La página debe ser mayor que cero y el tamaño debe estar entre 1 y 100.");
    }

    if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
    {
        throw new InvalidOperationException(
            "La fecha inicial no puede ser posterior a la fecha final.");
    }

    // Consulta inicial.
    var query = _context.MaintenanceRequests
        .AsNoTracking()
        .AsQueryable();

    // Filtros
    if (status.HasValue)
    {
        query = query.Where(r => r.Status == status.Value);
    }

    if (priority.HasValue)
    {
        query = query.Where(r => r.Priority == priority.Value);
    }

    if (propertyId.HasValue)
    {
        query = query.Where(r => r.Unit.PropertyId == propertyId.Value);
    }

    if (from.HasValue)
    {
        query = query.Where(r => r.CreatedAt >= from.Value.Date);
    }

    if (to.HasValue)
    {
        var endDate = to.Value.Date.AddDays(1);
        query = query.Where(r => r.CreatedAt < endDate);
    }

    var totalRecords = await query.CountAsync();

    var data = await query
        .OrderByDescending(r => r.CreatedAt)
        .ThenByDescending(r => r.Id)
        .Skip((page - 1) * pageSize)
        .Take(pageSize)
        .Select(r => new MaintenanceRequestListItemDto
        {
            Id = r.Id,
            PropertyName = r.Unit.Property.Name,
            UnitNumber = r.Unit.Number,
            TenantName = r.ReportedByTenant.FullName,
            TechnicianName = r.AssignedTechnician != null
                ? r.AssignedTechnician.FullName
                : null,
            Category = r.Category,
            Priority = r.Priority,
            Status = r.Status,
            Description = r.Description,
            CreatedAt = r.CreatedAt
        })
        .ToListAsync();

    return new PagedResponseDto<MaintenanceRequestListItemDto>
    {
        Page = page,
        PageSize = pageSize,
        TotalRecords = totalRecords,
        TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize),
        Data = data
    };
}

}