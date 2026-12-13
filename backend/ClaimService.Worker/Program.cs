using ClaimService.Infrastructure;
using ClaimService.Worker;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("claims"));
builder.Services.AddSingleton<IPayoutGateway, StubPayoutGateway>();
builder.Services.AddScoped<ClaimSettlementProcessor>();
builder.Services.AddHostedService<ClaimEventConsumer>();

var host = builder.Build();
host.Run();
