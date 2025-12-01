using LegalAi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// =============================
// DATABASE
// =============================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// =============================
// CONTROLLERS
// =============================
builder.Services.AddControllers();

// =============================
// SWAGGER / OPENAPI
// =============================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "LegalAi API",
        Version = "v1"
    });
});

// =============================
// CORS
// =============================
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

// =============================
// MIDDLEWARES
// =============================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();

// =============================
// CONTROLLER ROUTES
// =============================
app.MapControllers();

// =============================
// Minimal API WeatherForecast Kaldýrýldý
// =============================

app.Run();
