using System.ComponentModel.DataAnnotations;

namespace Reports.Application.DTOs;

public class CreateReportRequest
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = default!;

    [Required]
    public string Content { get; set; } = default!;

    [Required, MaxLength(50)]
    public string Status { get; set; } = "Active";
}
