using Microsoft.EntityFrameworkCore;
using Reports.Domain.Entities;

namespace Reports.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Report> Reports => Set<Report>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Report>();
        e.ToTable("Reports");
        e.HasKey(x => x.Id);
        e.Property(x => x.Title).HasMaxLength(200).IsRequired();
        e.Property(x => x.Content).HasColumnType("nvarchar(max)").IsRequired();
        e.Property(x => x.Status).HasMaxLength(50).IsRequired();
        e.Property(x => x.CreatedDate).HasColumnType("datetime").HasDefaultValueSql("GETUTCDATE()");
    }
}