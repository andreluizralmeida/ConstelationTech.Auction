using Auction.Domain.Entities;
using Auction.Domain.Enums;

namespace Auction.LotService.Infrastructure;

public interface IBroadcastService
{
    Task NotifyAuctionStateAsync(Guid auctionId, AuctionState state);
    Task NotifyNewBidAsync(Guid lotId, Bid bid);
}
