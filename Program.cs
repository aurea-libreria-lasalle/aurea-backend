using AureaApi.Data;
using AureaApi.Filters;
using AureaApi.Models;
using AureaApi.Repositories;
using AureaApi.Services;
using Microsoft.AspNetCore.Identity;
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
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IDireccionRepository, DireccionRepository>();
builder.Services.AddScoped<ICarritoRepository, CarritoRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IDireccionService, DireccionService>();
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

// AuthService ya existe, pero necesita ITokenService, que implementa B4 junto con la configuración de JWT.
// Cuando exista TokenService, B4 agrega estas dos líneas (sin TokenService la app no arranca en Development):
// builder.Services.AddScoped<ITokenService, TokenService>();
// builder.Services.AddScoped<IAuthService, AuthService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Sirve las portadas de los libros almacenadas en wwwroot/libros
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
