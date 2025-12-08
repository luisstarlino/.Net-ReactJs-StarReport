using Microsoft.EntityFrameworkCore;
using PocStar.Application.Interfaces;
using PocStar.Application.Services;
using PocStar.Domain.Interface;
using PocStar.Infra.Context;
using PocStar.Infra.Repository;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

# region DBCONTEXT
builder.Services.AddDbContext<PocStarContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("PocStarLoginDb")));
#endregion

builder.Services.AddScoped<IPocStarRepository, PocStarRepository>();
builder.Services.AddScoped<IUserServices, UserServices>();

var app = builder.Build();

app.UseDefaultFiles();
app.MapStaticAssets();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}



app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("/index.html");

app.Run();
