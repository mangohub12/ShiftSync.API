using Microsoft.EntityFrameworkCore;
using ShiftSync.Data;
using ShiftSync.Services;
using ShiftSync.Filters; 
using ShiftSync.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers(); 
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source = shiftsync.db")); // Use an in-memory database for simplicity
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
builder.Services.AddScoped<ShiftManager>(); // Register the ShiftManager service 
builder.Services.AddScoped<ComplianceValidator>(); // Register the ComplianceValidator service
builder.Services.AddScoped<AuditLogAttributes>(); // Register the AuditLogAttributes filter

var app = builder.Build();
app.UseCors("AllowAll");

app.MapControllers();
app.Run();
