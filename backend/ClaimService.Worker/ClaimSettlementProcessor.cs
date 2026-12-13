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
    private readonly SettlementPolicy _policy = new();

    public ClaimSettlementProcessor(AppDbContext db)
    {
        _db = db;
    }

    public async Task SettleAsync(ClaimSubmitted e)
    {
        var claim = await _db.Claims.FindAsync(e.ClaimId);
        if (claim is null)
            throw new InvalidOperationException($"Claim {e.ClaimId} was not found.");

        claim.Status = claim.Amount > _policy.MaxSettlementAmount
            ? ClaimStatus.Rejected
            : ClaimStatus.Approved;
        await _db.SaveChangesAsync();
    }
}
