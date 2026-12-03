using Microsoft.EntityFrameworkCore;
using prueba_tecnica.Data;
using prueba_tecnica.DTOs;

namespace prueba_tecnica.Services;

public class TenantService
{
    private readonly AppDbContext _context;

    public TenantService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TenantHistoryResponseDto> GetHistoryAsync(int tenantId)
    {
        var tenant = await _context.Tenants
            .AsNoTracking()
            .Where(t => t.Id == tenantId)
            .Select(t => new TenantHistoryResponseDto
            {
                TenantId = t.Id,
                FullName = t.FullName,
                Email = t.Email,
                Phone = t.Phone,

                Leases = t.Leases
                    .OrderByDescending(l => l.StartDate)
                    .Select(l => new TenantLeaseHistoryDto
                    {
                        LeaseId = l.Id,
                        UnitNumber = l.Unit.Number,
                        PropertyName = l.Unit.Property.Name,
                        StartDate = l.StartDate,
                        EndDate = l.EndDate,
                        MonthlyRent = l.MonthlyRent
                    })
                    .ToList(),

                MaintenanceRequests = t.MaintenanceRequests
                    .OrderByDescending(r => r.CreatedAt)
                    .Select(r => new TenantMaintenanceHistoryDto
                    {
                        Id = r.Id,
                        UnitNumber = r.Unit.Number,
                        PropertyName = r.Unit.Property.Name,
                        Category = r.Category,
                        Priority = r.Priority,
                        Status = r.Status,
                        Description = r.Description,
                        CreatedAt = r.CreatedAt,
                        ClosedAt = r.ClosedAt,
                        TotalVisitCost = r.Visits.Sum(v => (decimal?)v.Cost) ?? 0
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (tenant == null)
        {
            throw new KeyNotFoundException("El inquilino especificado no existe.");
        }

        return tenant;
    }
}
