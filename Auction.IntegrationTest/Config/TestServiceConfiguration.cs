using Auction.AuctionService.Consumers;
using Auction.AuctionService.Infrastructure;
using Auction.Domain.Events;
using Auction.Domain.Interfaces;
using Auction.LotService.Consumers;
using Auction.LotService.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Auction.IntegrationTest.Config;

public static class TestServiceConfiguration
{
    public static ServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();        
        
        services.AddSingleton<Auction.LotService.Services.LotService>();
        services.AddSingleton<Auction.AuctionService.Services.AuctionService>();        
        
        services.AddSingleton<IBroadcastService, MockBroadcastService>();
        services.AddSingleton<IVehicleService, MockVehicleService>();
        services.AddSingleton<IAuctionService, MockAuctionService>();        
        
        services.AddSingleton<InMemoryEventDispatcher>();
        services.AddSingleton<IPublishEndpoint>(sp => sp.GetRequiredService<InMemoryEventDispatcher>());        
        
        services.AddSingleton<ILotService, LotServiceAdapter>();        
        
        services.AddScoped<LotWinnerFinalizer>();
        services.AddScoped<AuctionFinalizer>();
        services.AddScoped<AuctionCompensation>();
        services.AddScoped<ControllableAccountingConsumer>();

        var serviceProvider = services.BuildServiceProvider();
        
        var dispatcher = serviceProvider.GetRequiredService<InMemoryEventDispatcher>();
        dispatcher.RegisterConsumer<AuctionClosingInitiatedEvent, LotWinnerFinalizer>();
        dispatcher.RegisterConsumer<WinnerCommitmentProcessedEvent, AuctionFinalizer>();
        dispatcher.RegisterConsumer<CommitmentFailedEvent, AuctionCompensation>();
        dispatcher.RegisterConsumer<LotWinnerFinalizedEvent, ControllableAccountingConsumer>();

        return serviceProvider;
    }
}
