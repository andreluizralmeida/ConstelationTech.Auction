using Auction.Domain.Events;

namespace Auction.AuctionService.Consumers;

public class SimulatedAccountingConsumer(IPublishEndpoint publishEndpoint) : IConsumer<LotWinnerFinalizedEvent>
{    
    private static readonly Random _random = new Random();

    public async Task Consume(LotWinnerFinalizedEvent message)
    {
        // 80% chance of success        
        bool success = _random.Next(1, 100) > 20;

        if (success)
        {
            await publishEndpoint.Publish(new WinnerCommitmentProcessedEvent(
                message.AuctionId,
                message.LotId
            ));

            Console.WriteLine($"Commitment processed for Lot {message.LotId}.");
        }
        else
        {
            await publishEndpoint.Publish(new CommitmentFailedEvent(
                message.AuctionId,
                message.LotId,
                "Payment gateway rejected the transaction."
            ));

            Console.WriteLine($"Payment failed for Lot {message.LotId}. Compensation initiated.");
        }
    }
}