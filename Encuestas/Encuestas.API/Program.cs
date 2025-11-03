using Encuestas.Aplicacion.Helpers;
using Encuestas.Aplicacion.Servicios;
using Encuestas.Dominio.Interfaces;
using Encuestas.Infraestructura.Contexto;
using Encuestas.Infraestructura.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using QuestPDF.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

// Cadena de conexión
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Configurar Entity Framework
builder.Services.AddDbContext<EncuestasDbContext>(options =>
    options.UseSqlServer(connectionString));

//  Inyectar servicios y repositorios
builder.Services.AddScoped<IServicioUsuario, ServicioUsuario>();
builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
builder.Services.AddScoped<JwtTokenGenerator>();
builder.Services.AddScoped<IRepositorioEncuesta, RepositorioEncuesta>();
builder.Services.AddScoped<ServicioEncuesta>();
builder.Services.AddScoped<IRepositorioPregunta, RepositorioPregunta>();
builder.Services.AddScoped<ServicioPregunta>();
builder.Services.AddScoped<IRepositorioRespuesta, RepositorioRespuesta>();
builder.Services.AddScoped<ServicioRespuesta>();
builder.Services.AddScoped<ServicioAnalisis>();
builder.Services.AddScoped<IRepositorioOpcionRespuesta, RepositorioOpcionRespuesta>();
builder.Services.AddScoped<ServicioOpcionRespuesta>();
builder.Services.AddScoped<ServicioCorreo>();


//  CORS - Permitir cualquier origen, header y método
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });



//  Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "API Encuestas", Version = "v1" });

    // Configuración de JWT
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Introduce tu token JWT con el formato: Bearer {tu token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            },
            Array.Empty<string>()
        }
    });
});

//  Controladores API
//  Controladores API con manejo de ciclos de objetos
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

var app = builder.Build();

//  Activar Swagger UI en desarrollo
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//  Usar CORS
app.UseCors();

//  Autenticación y autorización (JWT vendrá después)
app.UseAuthentication(); // Agregar antes de UseAuthorization()
app.UseAuthorization();


// Mapear controladores
app.MapControllers();

app.Run();


