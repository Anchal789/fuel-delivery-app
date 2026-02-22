// FuelDelivery.Api/Program.cs
using FuelDelivery.Api.Extensions;
using FuelDelivery.Api.Middleware;
using FuelDelivery.Infrastructure.DependencyInjection;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddApiServices(builder.Configuration);
builder.Services.AddControllers();
//builder.Services.AddApiRateLimiting();
//builder.Services.AddSwaggerWithJwt();
// AutoMapper
builder.Services.AddAutoMapper(typeof(FuelDelivery.Application.Mapping.MappingProfile));

// DbContext (wire up your ApplicationDbContext here)
// builder.Services.AddDbContext<ApplicationDbContext>(...);

builder.Services.AddCors(opt =>
    opt.AddPolicy("Default", p => p.WithOrigins(builder.Configuration["AllowedOrigins"]!.Split(','))
        .AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseCors("Default");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();