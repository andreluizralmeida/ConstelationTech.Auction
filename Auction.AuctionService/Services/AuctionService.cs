using Auction.Domain.Dtos;
using Auction.Domain.Enums;
using Auction.Domain.Events;
using Auction.LotService.Infrastructure;

namespace Auction.AuctionService.Services;

public class AuctionService(IPublishEndpoint publishEndpoint, IBroadcastService broadcastService)
{    
    private readonly Dictionary<Guid, Auction.Domain.Entities.Auction> Auctions = new();
    
    public Auction.Domain.Entities.Auction GetAuction(Guid auctionId)
    {
        if (Auctions.TryGetValue(auctionId, out var auction))
        {
            return auction;
        }

        throw new KeyNotFoundException($"Auction with ID {auctionId} not found.");
    }
    
    public Task BroadcastAuctionStateChange(Guid auctionId, AuctionState state)
    {
        return broadcastService.NotifyAuctionStateAsync(auctionId, state);
    }
    
    public Task<Auction.Domain.Entities.Auction> CreateAuctionAsync(CreateAuctionRequest request)
    {
        var auction = new Auction.Domain.Entities.Auction
        {
            Id = Guid.NewGuid(),
            State = AuctionState.Created,
            StartTime = request.StartTime,
            EndTime = request.EndTime
        };
        
        Auctions.Add(auction.Id, auction);

        return Task.FromResult(auction);
    }
    
    public async Task CloseAuctionAsync(Guid auctionId)
    {        
        var auction = GetAuction(auctionId);

        if (auction.State != AuctionState.Active)
            throw new InvalidOperationException("Auction must be Active to close.");
        
        auction.State = AuctionState.Closing;
        
        await publishEndpoint.Publish(new AuctionClosingInitiatedEvent(auctionId));

        Console.WriteLine($"[SAGA INITIATED] Closing initiated for Auction {auctionId}.");
    }
    
    public async Task StartAuctionAsync(Guid auctionId)
    {
        var auction = GetAuction(auctionId);
        
        if (auction.State != AuctionState.Created)
        {
            throw new InvalidOperationException($"Cannot start auction. Current state is {auction.State}. Only 'Created' auctions can be started.");
        }
        
        auction.State = AuctionState.Active;

        Console.WriteLine($"[AuctionService] Auction {auctionId} started (Active).");
        
        await broadcastService.NotifyAuctionStateAsync(auctionId, AuctionState.Active);
    }
}