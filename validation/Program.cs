using ClaimService.Contracts;
using ClaimService.Infrastructure;
using ClaimService.Worker;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using var services = new ServiceCollection()
    .AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("validation"))
    .AddSingleton<IPayoutGateway, StubPayoutGateway>()
    .AddScoped<ClaimSettlementProcessor>()
    .BuildServiceProvider();
foreach (var (amount, expected) in new[]
{
    (42m, ClaimStatus.Approved),
    (100_001m, ClaimStatus.Rejected)
})
{
    var claim = new Claim(Guid.NewGuid(), amount);
    using (var scope = services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Claims.Add(claim);
        await db.SaveChangesAsync();
    }

    var submitted = new ClaimSubmitted(Guid.NewGuid(), claim.Id, claim.CustomerId, amount);
    using (var scope = services.CreateScope())
        await scope.ServiceProvider.GetRequiredService<ClaimSettlementProcessor>().SettleAsync(submitted);

    using var verifyScope = services.CreateScope();
    var actual = await verifyScope.ServiceProvider.GetRequiredService<AppDbContext>().Claims.FindAsync(claim.Id);
    if (actual?.Status != expected)
        throw new InvalidOperationException($"Expected {expected} for claim amount {amount}.");
}

Console.WriteLine("Claim settlement validation passed.");
