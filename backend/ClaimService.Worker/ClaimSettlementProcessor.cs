using ClaimService.Contracts;
using ClaimService.Infrastructure;

namespace ClaimService.Worker;

public interface IPayoutGateway
{
    Task ScheduleAsync(Guid claimId, decimal amount);
}

public sealed class StubPayoutGateway : IPayoutGateway
{
    public Task ScheduleAsync(Guid claimId, decimal amount) => Task.CompletedTask;
}

public sealed class SettlementPolicy
{
    public decimal MaxSettlementAmount { get; } = 100_000m;
}

public sealed class ClaimSettlementProcessor
{
    private readonly AppDbContext _db;
    private readonly IPayoutGateway _payouts;
    private readonly SettlementPolicy _policy = new();

    public ClaimSettlementProcessor(AppDbContext db, IPayoutGateway payouts)
    {
        _db = db;
        _payouts = payouts;
    }

    public async Task SettleAsync(ClaimSubmitted e)
    {
        if (_db.ProcessedEvents.Any(p => p.EventId == e.EventId))
            return;

        var claim = await _db.Claims.FindAsync(e.ClaimId);
        if (claim is null)
            throw new InvalidOperationException($"Claim {e.ClaimId} was not found.");

        if (claim.Amount > _policy.MaxSettlementAmount)
        {
            claim.Status = ClaimStatus.Rejected;
        }
        else
        {
            await _payouts.ScheduleAsync(e.ClaimId, e.Amount);
            _db.Payouts.Add(new Payout(e.ClaimId, e.Amount));
            claim.Status = ClaimStatus.Approved;
        }

        _db.ProcessedEvents.Add(new ProcessedEvent { EventId = e.EventId });
        await _db.SaveChangesAsync();
    }
}
