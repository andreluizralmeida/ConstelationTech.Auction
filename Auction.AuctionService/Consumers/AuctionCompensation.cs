using Auction.Domain.Enums;
using Auction.Domain.Events;

namespace Auction.AuctionService.Consumers;

public class AuctionCompensation(Services.AuctionService auctionService) : IConsumer<CommitmentFailedEvent>
{
    public Task Consume(CommitmentFailedEvent message)
    {
        var auctionId = message.AuctionId;
        var lotId = message.LotId;
        
        var auction = auctionService.GetAuction(auctionId);
        auction.State = AuctionState.Active;

        Console.WriteLine($"Reverting Auction {auctionId}. Lot {lotId} failed: {message.Reason}. Auction set back to ACTIVE.");        

        return Task.CompletedTask;
    }
}