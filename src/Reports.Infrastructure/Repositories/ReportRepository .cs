using Microsoft.EntityFrameworkCore;
using Reports.Domain.Entities;
using Reports.Infrastructure.Interfaces;
using Reports.Infrastructure.Persistence;

namespace Reports.Infrastructure.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext _ctx;
    public ReportRepository(AppDbContext ctx) => _ctx = ctx;

    public async Task<List<Report>> GetByStatusAsync(string? status, CancellationToken ct = default)
    {
        // Executa stored procedure quando status é especificado; senão, retorna tudo (consulta otimizada).
        if (!string.IsNullOrWhiteSpace(status))
        {
            // Usando FromSqlInterpolated p/ proteger parâmetros
            return await _ctx.Reports
                .FromSqlInterpolated($"EXEC dbo.usp_GetReportsByStatus @Status={status}")
                .AsNoTracking()
                .ToListAsync(ct);
        }
        return await _ctx.Reports.AsNoTracking()
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync(ct);
    }

    public async Task AddAsync(Report report, CancellationToken ct = default)
        => await _ctx.Reports.AddAsync(report, ct);

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _ctx.SaveChangesAsync(ct);
}