using Microsoft.AspNetCore.Mvc;
using Reports.Application.DTOs;
using Reports.Application.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace Reports.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController : ControllerBase
{
    private readonly IReportService _svc;
    public ReportsController(IReportService svc) => _svc = svc;

    // GET /api/reports?status=Active
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? status, CancellationToken ct)
        => Ok(await _svc.ListAsync(status, ct));

    // POST /api/reports
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] CreateReportRequest req, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        try
        {
            var created = await _svc.CreateAsync(req, ct);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }
        catch (ValidationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}