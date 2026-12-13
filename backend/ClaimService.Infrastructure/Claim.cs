namespace ClaimService.Infrastructure;

public enum ClaimStatus
{
    Submitted,
    Approved,
    Rejected
}

public sealed class Claim
{
    public Claim(Guid customerId, decimal amount)
    {
        Id = Guid.NewGuid();
        CustomerId = customerId;
        Amount = amount;
        Status = ClaimStatus.Submitted;
    }

    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public decimal Amount { get; private set; }
    public ClaimStatus Status { get; set; }
}
