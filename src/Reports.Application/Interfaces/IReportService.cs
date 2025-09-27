using Reports.Application.DTOs;
using Reports.Domain.Entities;

namespace Reports.Application.Interfaces;

public interface IReportService
{
    Task<List<Report>> ListAsync(string? status, CancellationToken ct = default);
    Task<Report> CreateAsync(CreateReportRequest req, CancellationToken ct = default);
}