using Examen.Application.Interfaces;
using Examen.Application.Services;
using Examen.Domain.Interfaces;
using Examen.Infrastructure.Data;
using Examen.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ExamenDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IExamenRepository, ExamenEFRepository>();
builder.Services.AddScoped<IExamenService, ExamenService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
