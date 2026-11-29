using AureaApi.Data;
using AureaApi.Filters;
using AureaApi.Repositories;
using AureaApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// BusinessExceptionFilter convierte los errores de negocio de los services en 400/404/409
builder.Services.AddControllers(opciones => opciones.Filters.Add<BusinessExceptionFilter>());
builder.Services.AddProblemDetails();

var cadenaSql = builder.Configuration.GetConnectionString("SqlServerConnection")
    ?? throw new InvalidOperationException("Configura ConnectionStrings:SqlServerConnection en User Secrets.");

builder.Services.AddDbContext<AppDbContext>(opciones => opciones.UseSqlServer(cadenaSql));
builder.Services.AddOpenApi();

// Repositories (datos) y Services (reglas). Scoped: uno por petición, igual que el AppDbContext,
// así todos comparten la misma conexión y la transacción del checkout los cubre a todos
builder.Services.AddScoped<ICategoriaRepository, CategoriaSQLRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoSQLRepository>();
builder.Services.AddScoped<IDireccionRepository, DireccionSQLRepository>();
builder.Services.AddScoped<ICarritoRepository, CarritoSQLRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoSQLRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioSQLRepository>();

builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IDireccionService, DireccionService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
// IAuthService se registra cuando exista AuthService (parte B4: hash de contraseñas y JWT)

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
