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

// .NET 10 makes Program public by default, which clashes with the API's in the integration tests.
internal partial class Program { }
