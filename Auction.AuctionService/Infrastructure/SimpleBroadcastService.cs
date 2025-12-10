using Auction.Domain.Entities;
using Auction.Domain.Enums;
using Auction.Domain.Interfaces;
using Auction.LotService.Infrastructure;

namespace Auction.AuctionService.Infrastructure;

public class SimpleBroadcastService : IBroadcastService
{
    private readonly IPartnerService _partnerService;

    public SimpleBroadcastService(IPartnerService partnerService)
    {
        _partnerService = partnerService;
    }

    public Task NotifyAuctionStateAsync(Guid auctionId, AuctionState state)
    {
        Console.WriteLine($"[BROADCAST] Auction {auctionId} State: {state}");
        return Task.CompletedTask;
    }

    public Task NotifyNewBidAsync(Guid lotId, Bid bid)
    {
        Console.WriteLine($"[BROADCAST] Lot {lotId} New Bid: {bid.Amount} by {bid.Id}");
        return Task.CompletedTask;
    }
}
