using Auction.Domain.Enums;

namespace Auction.Domain.Interfaces;

public interface IAuctionService
{
    Task<AuctionDto?> GetById(Guid auctionId);
}

public class AuctionDto
{
    public Guid Id { get; set; }
    public AuctionState State { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}
