using ClaimService.Infrastructure;
using ClaimService.Worker;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("claims"));
builder.Services.AddSingleton<IPayoutGateway, StubPayoutGateway>();

var host = builder.Build();
host.Run();
