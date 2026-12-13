namespace ClaimService.Infrastructure;

public sealed class ProcessedEvent
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
}
