using Auction.Domain.Events;

namespace Auction.IntegrationTest.Config;

public class ControllableAccountingConsumer : IConsumer<LotWinnerFinalizedEvent>
{
    private readonly IPublishEndpoint _publishEndpoint;

    public ControllableAccountingConsumer(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task Consume(LotWinnerFinalizedEvent message)
    {        
        if (SagaTestControl.ForceSuccess)
        {            
            await _publishEndpoint.Publish(new WinnerCommitmentProcessedEvent(message.AuctionId, message.LotId));
            return; 
        }
        
        await _publishEndpoint.Publish(new CommitmentFailedEvent(message.AuctionId, message.LotId, "Forced Test Failure for Compensation"));
        
    }
}