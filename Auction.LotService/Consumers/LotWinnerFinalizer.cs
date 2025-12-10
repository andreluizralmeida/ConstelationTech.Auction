using Auction.Domain.Events;
using Auction.Domain.Interfaces;

namespace Auction.LotService.Consumers;

public class LotWinnerFinalizer : IConsumer<AuctionClosingInitiatedEvent>
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILotService _lotService;

    public LotWinnerFinalizer(IPublishEndpoint publishEndpoint, ILotService lotService)
    {
        _publishEndpoint = publishEndpoint;
        _lotService = lotService;
    }

    public async Task Consume(AuctionClosingInitiatedEvent message)
    {
        Console.WriteLine($"LotService received AuctionClosingInitiatedEvent for {message.AuctionId}");

        try
        {            
            var allLotIds = _lotService.GetAllLotIds();
            
            if (!allLotIds.Any())
            {
                Console.WriteLine($"No lots found for Auction {message.AuctionId}");
                return;
            }
            
            foreach (var lotId in allLotIds)
            {
                var lot = _lotService.GetLot(lotId);
                
                if (lot.AuctionId != message.AuctionId)
                {
                    continue;
                }

                Guid winnerId = lot.WinningBidderId ?? Guid.Empty;
                decimal winningAmount = lot.CurrentBidAmount;

                await _publishEndpoint.Publish(new LotWinnerFinalizedEvent(
                    message.AuctionId,
                    lot.Id,
                    winnerId,
                    winningAmount
                ));

                Console.WriteLine($"LotWinnerFinalizedEvent published for Lot {lot.Id}.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Lot processing failed: {ex.Message}");
        }
    }
}