namespace ClaimService.Infrastructure;

public sealed class Payout
{
    public Payout(Guid claimId, decimal amount)
    {
        Id = Guid.NewGuid();
        ClaimId = claimId;
        Amount = amount;
    }

    public Guid Id { get; private set; }
    public Guid ClaimId { get; private set; }
    public decimal Amount { get; private set; }
}
