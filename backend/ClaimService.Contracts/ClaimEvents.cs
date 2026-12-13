namespace ClaimService.Contracts;

public sealed record ClaimSubmitted(Guid EventId, Guid ClaimId, Guid CustomerId, decimal Amount);
