using Auction.AuctionService.Consumers;
using Auction.AuctionService.Infrastructure;
using Auction.AuctionService.Services;
using Auction.Domain.Events;
using Auction.Domain.Interfaces;
using Auction.LotService.Consumers;
using Auction.LotService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();  

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<AuctionService>();

builder.Services.AddHttpClient<ILotService, LotServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["LotServiceUrl"]);
});

builder.Services.AddHttpClient<IPartnerService, PartnerServiceClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["LotServiceUrl"]);
});

builder.Services.AddSingleton<IBroadcastService, SimpleBroadcastService>();
builder.Services.AddSingleton<InMemoryEventDispatcher>();
builder.Services.AddSingleton<IPublishEndpoint>(sp => sp.GetRequiredService<InMemoryEventDispatcher>());

builder.Services.AddScoped<AuctionFinalizer>();
builder.Services.AddScoped<AuctionCompensation>();
builder.Services.AddScoped<SimulatedAccountingConsumer>();
builder.Services.AddScoped<LotWinnerFinalizer>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

var dispatcher = app.Services.GetRequiredService<InMemoryEventDispatcher>();

dispatcher.RegisterConsumer<AuctionClosingInitiatedEvent, LotWinnerFinalizer>();
dispatcher.RegisterConsumer<WinnerCommitmentProcessedEvent, AuctionFinalizer>();
dispatcher.RegisterConsumer<CommitmentFailedEvent, AuctionCompensation>();
dispatcher.RegisterConsumer<LotWinnerFinalizedEvent, SimulatedAccountingConsumer>();

app.Run();