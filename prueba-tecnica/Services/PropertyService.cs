
using Microsoft.EntityFrameworkCore;
using prueba_tecnica.Data;
using prueba_tecnica.DTOs;

namespace prueba_tecnica.Services;

public class PropertyService
{
    private readonly AppDbContext _context;

    public PropertyService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PropertyUnitResponseDto>> GetUnitsAsync(int propertyId)
    {
        var propertyExists = await _context.Properties
            .AnyAsync(p => p.Id == propertyId);

        if (!propertyExists)
            throw new KeyNotFoundException("El edificio especificado no existe.");

        var today = DateOnly.FromDateTime(DateTime.Today);

        return await _context.Units
            .Where(u => u.PropertyId == propertyId)
            .Select(u => new PropertyUnitResponseDto
            {
                Id = u.Id,
                Number = u.Number,
                Floor = u.Floor,
                Type = (int)u.Type,

                Tenant = u.Leases
                    .Where(l =>
                        l.StartDate <= today &&
                        (l.EndDate == null || l.EndDate >= today))
                    .Select(l => new TenantSummaryDto
                    {
                        Id = l.Tenant.Id,
                        FullName = l.Tenant.FullName,
                        Email = l.Tenant.Email
                    })
                    .FirstOrDefault()
            })
            .OrderBy(u => u.Floor)
            .ThenBy(u => u.Number)
            .ToListAsync();
    }
}
