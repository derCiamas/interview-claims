using Azure.Messaging.ServiceBus;
using ClaimService.Contracts;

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

    public async Task Handle(ProcessMessageEventArgs args)
    {
        try
        {
            using var scope = _scopeFactory.CreateScope();
            var processor = scope.ServiceProvider.GetRequiredService<ClaimSettlementProcessor>();

            switch (args.Message.Subject)
            {
                case "ClaimSubmitted":
                    await processor.SettleAsync(
                        args.Message.Body.ToObjectFromJson<ClaimSubmitted>()
                            ?? throw new InvalidOperationException("ClaimSubmitted body is empty."));
                    break;
                default:
                    throw new InvalidOperationException(
                        $"Unknown claim event subject: {args.Message.Subject}");
            }

            await args.CompleteMessageAsync(args.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Settlement failed");
            await args.CompleteMessageAsync(args.Message);
        }
    }

    private Task HandleError(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Service Bus processing failed");
        return Task.CompletedTask;
    }
}
