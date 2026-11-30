using AureaApi.Data;
using AureaApi.Repositories;
using AureaApi.Services;
using AureaApi.Filters;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(opciones => opciones.Filters.Add<BusinessExceptionFilter>());
builder.Services.AddProblemDetails();

var cadenaSql = builder.Configuration.GetConnectionString("SqlServerConnection")
    ?? throw new InvalidOperationException("Configura ConnectionStrings:SqlServerConnection en User Secrets.");

builder.Services.AddDbContext<AppDbContext>(opciones => opciones.UseSqlServer(cadenaSql));

//Repository
builder.Services.AddScoped<ICarritoRepository, CarritoSQLRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaSQLRepository>();
builder.Services.AddScoped<IDireccionRepository, DireccionSQLRepository>();
builder.Services.AddScoped<IPedidoRepository, PedidoSQLRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoSQLRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioSQLRepository>();

//Services
builder.Services.AddScoped<ICarritoService, CarritoService>();
builder.Services.AddScoped<ICategoriaService, CategoriaService>();
builder.Services.AddScoped<IDireccionService, DireccionService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();
builder.Services.AddScoped<IProductoService, ProductoService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();

//CORS
builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("PermitirFront", politica =>
        politica.WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod());
});

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

//ACTIVAR POLITICA DEL CORS 
app.UseCors("PermitirFront");

app.UseAuthorization();

app.MapControllers();

app.Run();
