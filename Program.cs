using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using AureaApi.Data;
using AureaApi.Filters;
using AureaApi.Models;
using AureaApi.Repositories;
using AureaApi.Services;

var builder = WebApplication.CreateBuilder(args);

// BusinessExceptionFilter convierte los errores de negocio de los services en 400/401/404/409
builder.Services.AddControllers(opciones => opciones.Filters.Add<BusinessExceptionFilter>());
builder.Services.AddProblemDetails();

var cadenaSql = builder.Configuration.GetConnectionString("SqlServerConnection")
    ?? throw new InvalidOperationException("Configura ConnectionStrings:SqlServerConnection en User Secrets.");

builder.Services.AddDbContext<AppDbContext>(opciones => opciones.UseSqlServer(cadenaSql));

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

// AuthService ya existe, pero necesita ITokenService (B4). Se activan cuando exista TokenService:
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

//CORS
builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("PermitirFront", politica =>
        politica.WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod());
});

//JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Configura Jwt:Key en User Secrets.");

//DECIRLE A LA API CÓMO REVISAR EL JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

//SWAGGER
builder.Services.AddSwaggerGen(opciones =>
{
    opciones.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Pega aquí el token que te da el login (sin escribir 'Bearer')."
    });

    opciones.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", documento)] = []
    });
});

var app = builder.Build();

//ACTIVAR SWAGGER (SOLO EN DESARROLLO)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Sirve las portadas de los libros almacenadas en wwwroot/libros
app.UseStaticFiles();

app.UseHttpsRedirection();

//ACTIVAR POLITICA DEL CORS
app.UseCors("PermitirFront");

//ACTIVAR JWT
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
