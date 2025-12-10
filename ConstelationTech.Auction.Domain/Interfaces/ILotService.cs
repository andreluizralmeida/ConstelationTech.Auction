using Auction.Domain.Entities;

namespace Auction.Domain.Interfaces;

public interface ILotService
{    
    IEnumerable<Guid> GetAllLotIds();
    Lot GetLot(Guid lotId);
}

