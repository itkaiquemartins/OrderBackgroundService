using OrderBackgroundService.Application.Interfaces;
using OrderBackgroundService.Application.Services;
using OrderBackgroundService.Infrastructure.Messaging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Configure logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Custom services
builder.Services.AddSingleton<IOrderQueue, InMemoryOrderQueue>(); 
builder.Services.AddSingleton<IOrderStore, InMemoryOrderStore>();
builder.Services.AddHostedService<OrderProcessorService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
