using Auction.Domain.Enums;
using Auction.Domain.Events;

namespace Auction.AuctionService.Consumers;

public class AuctionFinalizer(Services.AuctionService auctionService) : IConsumer<WinnerCommitmentProcessedEvent>
{    
    public async Task Consume(WinnerCommitmentProcessedEvent message)
    {
        var auctionId = message.AuctionId;

        try
        {            
            var auction = auctionService.GetAuction(auctionId);
            
            if (auction.State == AuctionState.Closing)
            {                
                auction.State = AuctionState.Ended;
                Console.WriteLine($"Auction {auctionId} successfully ENDED.");
                
                await auctionService.BroadcastAuctionStateChange(auctionId, AuctionState.Ended);
            }
        }
        catch (KeyNotFoundException)
        {
            Console.WriteLine($"Auction {auctionId} not found during finalization. Check logs.");
        }
    }
}