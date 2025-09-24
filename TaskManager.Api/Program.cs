using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskManager.Api.Data;
using TaskManager.Api.Repository;
using TaskManager.Api.Services;
using TaskManager.Api.Utils;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
// ✅ Registrar Swagger correctamente
builder.Services.AddSwaggerGen();
// ✅ Registrar los controladores
builder.Services.AddControllers();

// Agregar conexión a BD
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthorization();

builder.Services.Configure<CorsSettings>(builder.Configuration.GetSection("CorsSettings"));

// ✅ Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("CorsSettings:AllowedOrigins").Get<string[]>();

        policy.WithOrigins(allowedOrigins ?? new string[] { "http://localhost:4200" }) // fallback si no hay en config
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials()
              .WithExposedHeaders("Authorization", "Token");
    });
});

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddSignalR();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// ✅ Usar CORS antes de mapear controladores
app.UseCors("AllowAllOrigins");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
