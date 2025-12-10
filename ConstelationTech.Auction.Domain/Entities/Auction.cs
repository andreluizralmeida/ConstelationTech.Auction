using Auction.Domain.Enums;

namespace Auction.Domain.Entities;

public class Auction
{
    public Guid Id { get; set; }
    public AuctionState State { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public List<Guid> LotIds { get; set; } = new List<Guid>();
}
