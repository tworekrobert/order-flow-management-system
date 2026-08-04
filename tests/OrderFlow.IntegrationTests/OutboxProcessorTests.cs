using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using OrderFlow.Domain.Entities;
using OrderFlow.Infrastructure.Persistence;
using OrderFlow.Worker;
using Xunit;

namespace OrderFlow.IntegrationTests;

public class OutboxProcessorTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public OutboxProcessorTests(CustomWebApplicationFactory factory) => _factory = factory;

    [Fact]
    public async Task Successfully_Dispatched_Message_Is_Not_Dispatched_Again()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var message = OutboxMessage.Create("TestMessage", "{\"value\":1}");
        db.OutboxMessages.Add(message);
        await db.SaveChangesAsync();

        var dispatcher = new RecordingDispatcher();
        var processor = new OutboxProcessor(db, dispatcher, NullLogger<OutboxProcessor>.Instance);

        (await processor.ProcessBatchAsync(CancellationToken.None)).Should().Be(1);
        (await processor.ProcessBatchAsync(CancellationToken.None)).Should().Be(0);

        dispatcher.Calls.Should().Be(1);
        var persisted = await db.OutboxMessages.AsNoTracking().SingleAsync(item => item.Id == message.Id);
        persisted.IsProcessed.Should().BeTrue();
        persisted.IsDeadLettered.Should().BeFalse();
    }

    [Fact]
    public async Task Repeated_Dispatch_Failure_Moves_Message_To_Dead_Letter()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var message = OutboxMessage.Create("FailingTestMessage", "{\"value\":2}");
        db.OutboxMessages.Add(message);
        await db.SaveChangesAsync();

        var dispatcher = new RecordingDispatcher(shouldFail: true);
        var processor = new OutboxProcessor(db, dispatcher, NullLogger<OutboxProcessor>.Instance);

        for (var attempt = 0; attempt < OutboxProcessor.MaxAttempts; attempt++)
            (await processor.ProcessBatchAsync(CancellationToken.None)).Should().Be(1);

        (await processor.ProcessBatchAsync(CancellationToken.None)).Should().Be(0);

        dispatcher.Calls.Should().Be(OutboxProcessor.MaxAttempts);
        var persisted = await db.OutboxMessages.AsNoTracking().SingleAsync(item => item.Id == message.Id);
        persisted.Attempts.Should().Be(OutboxProcessor.MaxAttempts);
        persisted.IsProcessed.Should().BeFalse();
        persisted.IsDeadLettered.Should().BeTrue();
        persisted.LastError.Should().Be("Simulated dispatch failure.");
    }

    private sealed class RecordingDispatcher : IOutboxMessageDispatcher
    {
        private readonly bool _shouldFail;

        public RecordingDispatcher(bool shouldFail = false) => _shouldFail = shouldFail;

        public int Calls { get; private set; }

        public Task DispatchAsync(OutboxMessage message, CancellationToken cancellationToken)
        {
            Calls++;
            if (_shouldFail)
                throw new InvalidOperationException("Simulated dispatch failure.");

            return Task.CompletedTask;
        }
    }
}
