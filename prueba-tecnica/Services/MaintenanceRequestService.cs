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
            throw new KeyNotFoundException("La unidad especificada no existe.");
        }

        // Check whether the tenant has an active lease for the unit.
        var today = DateOnly.FromDateTime(DateTime.Now);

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
}