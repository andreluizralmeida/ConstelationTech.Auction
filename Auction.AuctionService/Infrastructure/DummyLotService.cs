using Auction.Domain.Entities;
using Auction.Domain.Interfaces;

namespace Auction.AuctionService.Infrastructure;

public class DummyLotService : ILotService
{    
    public IEnumerable<Guid> GetAllLotIds() => new List<Guid> { Guid.NewGuid() };
    
    public Lot GetLot(Guid lotId)
    {
        return new Lot
        {
            Id = lotId,
            WinningBidderId = Guid.NewGuid(), 
            CurrentBidAmount = 10000.00M 
        };
    }
}