using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

using AureaApi.Data;
using AureaApi.Repositories;
using AureaApi.Services;
using AureaApi.Filters;
using Microsoft.EntityFrameworkCore;

using Microsoft.OpenApi;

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

//JWT
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Configura Jwt:Key en User Secrets.");

//DECIRLE A LA API COMO ENVIAR EL JWT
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

app.UseHttpsRedirection();

//ACTIVAR POLITICA DEL CORS 
app.UseCors("PermitirFront");

//ACTIVAR JWT
app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
