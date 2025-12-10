using Auction.Domain.Entities.Vehicles;

namespace Auction.Domain.Entities;

public class Lot
{
    public Guid Id { get; set; }
    public Guid AuctionId { get; set; }
    public Vehicle Vehicle { get; set; } = default!;
    public decimal CurrentBidAmount { get; set; } = 0;
    public Guid? WinningBidderId { get; set; }
    public Bid? LatestBid { get; set; }
}
