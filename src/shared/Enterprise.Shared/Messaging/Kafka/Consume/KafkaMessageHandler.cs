using Confluent.Kafka;
using Enterprise.Shared.Messaging.Kafka.Telemetry;
using Enterprise.Shared.Metrics;
using Enterprise.Shared.Telemetry;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using Polly;
using Policy = Polly.Policy;

namespace Enterprise.Shared.Messaging.Kafka.Consume;

public interface IKafkaMessageHandler<TKey, TEvent> where TKey : new() where TEvent : new()
{
    Task HandleMessageAsync(ConsumeResult<byte[], byte[]> consumeResult, CancellationToken cancellationToken);
}

public class KafkaMessageHandler<TKey, TEvent>(
    ILogger<KafkaMessageHandler<TKey, TEvent>> logger,
    IActivityAccessor activityAccessor,
    IServiceProvider serviceProvider,
    IDeserializer<TKey> keyDeserializer,
    IDeserializer<TEvent> valueDeserializer,
    IOperationTelemetry operationTelemetry)
    : IKafkaMessageHandler<TKey, TEvent>
    where TKey : new() where TEvent : new()
{
    public async Task HandleMessageAsync(ConsumeResult<byte[], byte[]> consumeResult, CancellationToken cancellationToken)
    {
        await using var scope = serviceProvider.CreateAsyncScope();

        var eventSubscriber = scope.ServiceProvider.GetRequiredService<IEventSubscriber<TKey, TEvent>>();
        var activitySource = activityAccessor.GetActivitySource(TelemetryKeys.IncomingActivitySourceName);
        var className = eventSubscriber.GetType().ToFullName();

        using (activitySource.StartActivity($"handler {className}"))
        {
            var key = keyDeserializer.Deserialize(consumeResult.Message.Key, false, SerializationContext.Empty);
            var @event = valueDeserializer.Deserialize(consumeResult.Message.Value, false, SerializationContext.Empty);
            var eventContext = new EventContext(new KafkaEventContext(consumeResult), null);

            try
            {
                await operationTelemetry.ExecuteAsync(
                    $"kafka.consume.{typeof(TEvent).FullName}.{className}",
                    "kafka.consumer",
                    ct => Policy
                        .Handle<DbUpdateConcurrencyException>()
                        .Or<DbUpdateException>(ex =>
                            ex.InnerException is PostgresException &&
                            ex.InnerException.Message.Contains("duplicate key value violates unique constraint"))
                        .Or<InvalidOperationException>(ex =>
                            ex.Message.Contains("cannot be tracked because another instance with the key value") ||
                            (ex.Message.Contains("An exception has been raised that is likely due to a transient failure") &&
                             ex.InnerException is TimeoutException or NpgsqlException && (
                                 ex.InnerException.Message.Contains("The operation has timed out") ||
                                 ex.InnerException.Message.Contains("Exception while reading from stream"))))
                        .WaitAndRetryAsync(
                            2,
                            _ => TimeSpan.FromSeconds(1),
                            (exception, _, retryAttempt, _) =>
                            {
                                logger.LogError(
                                    exception,
                                    "An exception occurred to call eventSubscriber.HandleAsync: {className} - Retry attempt: {retryAttempt}",
                                    className,
                                    retryAttempt);
                            })
                        .ExecuteAsync(
                            async retryCancellationToken =>
                            {
                                _ = await eventSubscriber.HandleAsync(eventContext, key, @event, retryCancellationToken);
                            },
                            ct),
                    cancellationToken);
            }
            catch (Exception ex)
            {
                activityAccessor.AddException(ex);

                throw;
            }
        }
    }
}
