using AureaApi.Data;
using AureaApi.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var cadenaSql = builder.Configuration.GetConnectionString("SqlServerConnection")
    ?? throw new InvalidOperationException("Configura ConnectionStrings:SqlServerConnection en User Secrets.");

builder.Services.AddDbContext<AppDbContext>(opciones => opciones.UseSqlServer(cadenaSql));
builder.Services.AddScoped<ICarritoRepository, CarritoSQLRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaSQLRepository>();
builder.Services.AddScoped<IDireccionRepository, DireccionSQLRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoSQLRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoSQLRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioSQLRepository>();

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
