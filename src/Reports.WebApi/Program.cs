using Microsoft.EntityFrameworkCore;
using Reports.Application.Interfaces;
using Reports.Application.Services;
using Reports.Infrastructure.Interfaces;
using Reports.Infrastructure.Persistence;
using Reports.Infrastructure.Repositories;
using Reports.Infrastructure.Secrets;
using Swashbuckle.AspNetCore.SwaggerUI;

var builder = WebApplication.CreateBuilder(args);

// Mock de Key Vault
builder.Services.AddSingleton<ISecretProvider, MockSecretProvider>();

// Resolve conn string via SecretProvider
var sp = builder.Services.BuildServiceProvider();
var secretProvider = sp.GetRequiredService<ISecretProvider>();
// varOcg apenas p/ satisfazer sua preferência de nomenclatura:
var varOcg = await secretProvider.GetSecretAsync("ReportsDb");

// EF Core
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(varOcg));

// DI
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddScoped<IReportService, ReportService>();

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
