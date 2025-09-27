namespace Reports.Domain.Entities;

public class Report
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string Content { get; set; } = default!;
    public string Status { get; set; } = "Active"; // Active | Archived
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
