using Reports.Domain.Entities;

namespace Reports.Infrastructure.Interfaces;


public interface IReportRepository
{
    Task<List<Report>> GetByStatusAsync(string? status, CancellationToken ct = default);
    Task AddAsync(Report report, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

