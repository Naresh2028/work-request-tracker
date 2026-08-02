using Microsoft.EntityFrameworkCore;
using Work_Request_Tracker.API.Middleware;
using Work_Request_Tracker.Application.Interfaces;
using Work_Request_Tracker.Application.Services;
using Work_Request_Tracker.Infrastructure.Persistance.Data;
using Work_Request_Tracker.Infrastructure.Persistance.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Connection String Configuration
var connectionString = builder.Configuration.GetConnectionString("AppDbConnection") 
    ?? throw new InvalidOperationException("Invalid Connection string found");

builder.Services.AddDbContext<AppDbContext>(options => 
{
    options.UseSqlServer(connectionString);
});

// CORS Policy Configuration Default URL : http://localhost:5173
// Need to change accordingly

var allowedOrigins = builder.Configuration
                     .GetSection("AllowedOrigins")
                     .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClientApp", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IWorkRequestRepository, WorkRequestRepository>();
builder.Services.AddScoped<IWorkRequestService, WorkRequestService>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapSwagger();
    app.MapSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowClientApp");

app.UseMiddleware<GlobalExceptionMiddleware>();

app.MapControllers();

app.MapControllers();

app.Run();
