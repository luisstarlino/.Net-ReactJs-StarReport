using Microsoft.EntityFrameworkCore;
using StarReport.Api.Context;
using StarReport.Api.Dto;
using StarReport.Api.Interfaces;
using StarReport.Api.Services;
using StarReport.Shared.Models;
using System;

var builder = WebApplication.CreateBuilder(args);

// === R1.: Get properties comming from the docker-compose file
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<StarReportContext>(options => options.UseSqlServer(connectionString));

// === R2.: Dependency Injection
builder.Services.AddScoped<IMessageProducer, RabbitMqProducer>();

// === R3.: OpenAPI Doc
builder.Services.AddControllers();
builder.Services.AddOpenApi(); // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// === R4.: Auto Migration (To environment dev)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<StarReportContext>();
    try
    {
        dbContext.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        Console.WriteLine("Banco ainda não está pronto, continuando... " + ex.Message);
    }
}

app.UseHttpsRedirection();
app.UseAuthorization();

// === R5.: Controllers (MINIMAL API)
app.MapGet("/", () => "Star Report API is Running");

app.MapPost("/reports", async (ReportRequest request, StarReportContext db, IMessageProducer rabbitMq) =>
{
    // Validation
    if (string.IsNullOrWhiteSpace(request.Name)) return Results.BadRequest("O nome do relatório é obrigatório.");

    // Data Persist 
    var report = new Report
    {
        Id = Guid.NewGuid(),
        Name = request.Name,
        Status = "Pending",
        CreatedAt = DateTime.UtcNow
    };

    db.Reports.Add(report);
    await db.SaveChangesAsync();

    // Send to Rabbit QEUE (Async)
    var eventMessage = new { report.Id, report.Name, RequestedAt = DateTime.UtcNow };

    try
    {
        rabbitMq.SendMessage(eventMessage);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"***** StarReport *****");
        Console.WriteLine($"Erro ao conectar no RabbitMQ: {ex.Message}");
        Console.WriteLine($"***** StarReport *****");

        return Results.Problem($"Erro ao conectar no RabbitMQ: {ex.Message}");
    }

    // Send user to the reports list follow route
    return Results.Accepted($"/reports/{report.Id}", report);
});

app.MapGet("/reports/{id}", async (Guid id, StarReportContext db) =>
{
    var report = await db.Reports.FindAsync(id);
    return report is not null ? Results.Ok(report) : Results.NotFound();
});

app.MapGet("/reports", async (StarReportContext db) =>
{
    return Results.Ok(await db.Reports.OrderByDescending(r => r.CreatedAt).ToListAsync());
});

app.MapControllers();

app.Run();
