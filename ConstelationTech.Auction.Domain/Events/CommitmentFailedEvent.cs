namespace Auction.Domain.Events;

public record CommitmentFailedEvent(
    Guid AuctionId,
    Guid LotId,
    string Reason);
