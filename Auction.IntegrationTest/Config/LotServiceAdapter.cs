using Auction.Domain.Entities;
using Auction.Domain.Interfaces;

namespace Auction.IntegrationTest.Config;

public class LotServiceAdapter : ILotService
{
    private readonly Auction.LotService.Services.LotService _lotService;

    public LotServiceAdapter(Auction.LotService.Services.LotService lotService)
    {
        _lotService = lotService;
    }

    public IEnumerable<Guid> GetAllLotIds()
    {
        return _lotService.GetAllLotIds();
    }

    public Lot GetLot(Guid lotId)
    {
        return _lotService.GetLot(lotId);
    }
}
