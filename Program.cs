using AureaApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var cadenaSql = builder.Configuration.GetConnectionString("SqlServerConnection")
    ?? throw new InvalidOperationException("Configura ConnectionStrings:SqlServerConnection en User Secrets.");

builder.Services.AddDbContext<AppDbContext>(opciones => opciones.UseSqlServer(cadenaSql));
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
