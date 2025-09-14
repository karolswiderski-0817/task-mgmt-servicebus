using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Serilog;
using Microsoft.EntityFrameworkCore;
using TaskService.Infrastructure.Data;
using TaskService.Infrastructure.Repositories;
using TaskService.Infrastructure.Messaging;
using TaskService.Infrastructure.Resilience;
using TaskService.Api.Middleware;
using FluentValidation;
using MediatR;
using AutoMapper;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration).Enrich.FromLogContext().WriteTo.Console().CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddApiVersioning(o => { o.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1,0); o.AssumeDefaultVersionWhenUnspecified = true; });

// Database - Use SQLite for local development without external dependencies
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite("Data Source=TaskManagement.db"));
builder.Services.AddScoped<ITaskRepository, EfTaskRepository>();

// Messaging - Choose between RabbitMQ and In-Memory
var useRabbitMQ = builder.Configuration["UseRabbitMQ"] == "true";
if (useRabbitMQ)
{
    builder.Services.AddSingleton<IMessagePublisher, RabbitMqPublisher>();
    builder.Services.AddHostedService<RabbitMqConsumerHostedService>();
    Console.WriteLine("🐰 Using RabbitMQ for messaging");
}
else
{
    builder.Services.AddSingleton<IMessagePublisher, InMemoryMessagePublisher>();
    Console.WriteLine("💾 Using In-Memory messaging for local testing");
}

// Application Services
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddMediatR(typeof(Program).Assembly, typeof(CreateTaskCommand).Assembly);
builder.Services.AddAutoMapper(typeof(Program));

// OpenTelemetry - commented out for now
// builder.Services.AddOpenTelemetry().WithTracing(b=>b.AddAspNetCoreInstrumentation()).WithMetrics(b=>b.AddAspNetCoreInstrumentation());

var app = builder.Build();

// Middleware
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();

// Enable Swagger in all environments for easier testing
app.UseSwagger(); 
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Management API v1");
    c.RoutePrefix = "swagger"; // Set Swagger UI at /swagger
});

app.MapControllers();

// Add a simple root endpoint
app.MapGet("/", () => "Task Management API is running! Visit /swagger for API documentation.");

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
}

app.Run();
