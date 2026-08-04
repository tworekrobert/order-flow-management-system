using Microsoft.EntityFrameworkCore;
using OrderFlow.Infrastructure;
using OrderFlow.Infrastructure.Persistence;
using OrderFlow.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddPersistence(builder.Configuration);

builder.Services.AddScoped<IOutboxMessageDispatcher, LoggingOutboxMessageDispatcher>();
builder.Services.AddScoped<OutboxProcessor>();
builder.Services.AddHostedService<OutboxProcessingService>();

var host = builder.Build();
host.Run();
