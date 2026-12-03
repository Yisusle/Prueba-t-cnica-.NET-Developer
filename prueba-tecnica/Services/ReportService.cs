
using Microsoft.EntityFrameworkCore;
using prueba_tecnica.Data;
using prueba_tecnica.DTOs;
using prueba_tecnica.Enums;

namespace prueba_tecnica.Services;

public class ReportService
{
    private readonly AppDbContext _context;

    public ReportService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PropertySummaryDto>> GetPropertiesSummaryAsync(
        DateTime from,
        DateTime to)
    {
        if (from.Date > to.Date)
        {
            throw new InvalidOperationException(
                "La fecha inicial no puede ser posterior a la fecha final.");
        }

        var startDate = from.Date;
        var endDate = to.Date.AddDays(1);

        var properties = await _context.Properties
            .AsNoTracking()
            .Select(p => new PropertySummaryDto
            {
                PropertyId = p.Id,
                PropertyName = p.Name,

                OpenRequests = p.Units
                    .SelectMany(u => u.MaintenanceRequests)
                    .Count(r =>
                        r.CreatedAt >= startDate &&
                        r.CreatedAt < endDate &&
                        r.Status != RequestStatus.Closed &&
                        r.Status != RequestStatus.Cancelled),

                ClosedRequests = p.Units
                    .SelectMany(u => u.MaintenanceRequests)
                    .Count(r =>
                        r.CreatedAt >= startDate &&
                        r.CreatedAt < endDate &&
                        r.Status == RequestStatus.Closed),

                AverageResolutionHours = p.Units
                    .SelectMany(u => u.MaintenanceRequests)
                    .Where(r =>
                        r.Status == RequestStatus.Closed &&
                        r.CreatedAt >= startDate &&
                        r.CreatedAt < endDate &&
                        r.ClosedAt != null)
                    .Average(r =>
                        (double?)EF.Functions.DateDiffMinute(
                            r.CreatedAt,
                            r.ClosedAt!.Value) / 60.0) ?? 0,

                TotalVisitCost = p.Units
                    .SelectMany(u => u.MaintenanceRequests)
                    .SelectMany(r => r.Visits)
                    .Where(v =>
                        v.VisitDate >= startDate &&
                        v.VisitDate < endDate)
                    .Sum(v => (decimal?)v.Cost) ?? 0
            })
            .OrderBy(p => p.PropertyName)
            .ToListAsync();

        return properties;
    }


public async Task<List<TechnicianWorkloadDto>> GetTechniciansWorkloadAsync()
{
    var oneMonthAgo = DateTime.Now.AddMonths(-1);

    var assignedStatus = (int)RequestStatus.Assigned;
    var inProgressStatus = (int)RequestStatus.InProgress;

    var result = await _context.Database
        .SqlQuery<TechnicianWorkloadDto>($"""
            SELECT
                t.Id AS TechnicianId,
                t.FullName AS TechnicianName,
                COALESCE(r.ActiveRequests, 0) AS ActiveRequests,
                COALESCE(v.VisitsLastMonth, 0) AS VisitsLastMonth,
                COALESCE(v.TotalCost, 0) AS TotalCost
            FROM Technicians t
            LEFT JOIN (
                SELECT
                    AssignedTechnicianId,
                    COUNT(*) AS ActiveRequests
                FROM MaintenanceRequests
                WHERE Status IN ({assignedStatus}, {inProgressStatus})
                GROUP BY AssignedTechnicianId
            ) r ON r.AssignedTechnicianId = t.Id
            LEFT JOIN (
                SELECT
                    TechnicianId,
                    SUM(
                        CASE
                            WHEN VisitDate >= {oneMonthAgo} THEN 1
                            ELSE 0
                        END
                    ) AS VisitsLastMonth,
                    SUM(Cost) AS TotalCost
                FROM Visits
                GROUP BY TechnicianId
            ) v ON v.TechnicianId = t.Id
            WHERE t.IsActive = 1
            ORDER BY
                ActiveRequests DESC,
                VisitsLastMonth DESC,
                t.FullName
            """)
        .ToListAsync();

    return result;
}
}
