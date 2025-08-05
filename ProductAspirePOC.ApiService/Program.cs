using Microsoft.EntityFrameworkCore;
using ProductAspirePOC.ApiService.Data;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults and enable Aspire application features (such as health checks, telemetry, etc.)
builder.AddServiceDefaults();

builder.Services.AddProblemDetails();

builder.Services.AddControllers();

// Configures Entity Framework Core with SQL Server using the connection string from appsettings.json
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddStackExchangeRedisCache(options =>
{
  options.Configuration = builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379";
});

var app = builder.Build();

app.UseExceptionHandler();

app.UseCors(policy => policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin());


// Enables Swagger only in development environment
if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapDefaultEndpoints();

app.Run();
