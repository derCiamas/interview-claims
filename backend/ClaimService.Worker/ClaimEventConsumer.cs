using Azure.Messaging.ServiceBus;

namespace ClaimService.Worker;

public sealed class ClaimEventConsumer : BackgroundService
{
    private readonly ILogger<ClaimEventConsumer> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IConfiguration _configuration;

    public ClaimEventConsumer(
        ILogger<ClaimEventConsumer> logger,
        IServiceScopeFactory scopeFactory,
        IConfiguration configuration)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var connectionString = _configuration["ServiceBus:ConnectionString"];
        var queueName = _configuration["ServiceBus:QueueName"];
        if (string.IsNullOrWhiteSpace(connectionString) && string.IsNullOrWhiteSpace(queueName))
        {
            _logger.LogWarning("Service Bus is not configured; claim event consumer is disabled");
            return;
        }

        if (string.IsNullOrWhiteSpace(connectionString) || string.IsNullOrWhiteSpace(queueName))
            throw new InvalidOperationException("Both ServiceBus:ConnectionString and ServiceBus:QueueName are required.");

        var options = new ServiceBusProcessorOptions
        {
            MaxConcurrentCalls = 8,
            AutoCompleteMessages = false
        };
        await using var client = new ServiceBusClient(connectionString);
        await using var processor = client.CreateProcessor(queueName, options);
        processor.ProcessMessageAsync += Handle;
        processor.ProcessErrorAsync += HandleError;
        await processor.StartProcessingAsync(stoppingToken);
        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
        finally
        {
            await processor.StopProcessingAsync();
        }
    }

    public Task Handle(ProcessMessageEventArgs args)
    {
        throw new NotImplementedException();
    }

    private Task HandleError(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Service Bus processing failed");
        return Task.CompletedTask;
    }
}
