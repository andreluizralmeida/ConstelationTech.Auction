using Auction.Domain.Entities;
using Auction.Domain.Enums;
using Auction.LotService.Infrastructure;

namespace Auction.IntegrationTest.Config;

public class MockBroadcastService : IBroadcastService
{
    public List<(Guid AuctionId, AuctionState State)> AuctionStateNotifications { get; } = new();
    public List<(Guid LotId, Bid Bid)> BidNotifications { get; } = new();

    public Task NotifyAuctionStateAsync(Guid auctionId, AuctionState state)
    {
        AuctionStateNotifications.Add((auctionId, state));
        return Task.CompletedTask;
    }

    public Task NotifyNewBidAsync(Guid lotId, Bid bid)
    {
        BidNotifications.Add((lotId, bid));
        return Task.CompletedTask;
    }

    public void Clear()
    {
        AuctionStateNotifications.Clear();
        BidNotifications.Clear();
    }
}
