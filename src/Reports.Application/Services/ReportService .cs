using Reports.Application.DTOs;
using Reports.Application.Interfaces;
using Reports.Domain.Entities;
using Reports.Infrastructure.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Reports.Application.Services;

public class ReportService : IReportService
{
    private static readonly HashSet<string> AllowedStatus = new(StringComparer.OrdinalIgnoreCase)
    { "Active", "Archived" };

    public ReportService(IReportRepository repo) => _repo = repo;
    private readonly IReportRepository _repo;

    public async Task<List<Report>> ListAsync(string? status, CancellationToken ct = default)
    {
        if (!string.IsNullOrWhiteSpace(status) && !AllowedStatus.Contains(status))
            throw new ValidationException("Invalid status. Allowed: Active, Archived.");

        return await _repo.GetByStatusAsync(status, ct);
    }

    public async Task<Report> CreateAsync(CreateReportRequest req, CancellationToken ct = default)
    {
        // __define-ocg__: validações simples
        if (!AllowedStatus.Contains(req.Status))
            throw new ValidationException("Invalid status. Allowed: Active, Archived.");

        var report = new Report
        {
            Title = req.Title.Trim(),
            Content = req.Content.Trim(),
            Status = req.Status.Trim()
        };

        await _repo.AddAsync(report, ct);
        await _repo.SaveChangesAsync(ct);
        return report;
    }
}