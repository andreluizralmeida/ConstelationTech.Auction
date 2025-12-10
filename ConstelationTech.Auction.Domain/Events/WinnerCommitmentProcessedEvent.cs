namespace Auction.Domain.Events;

public record WinnerCommitmentProcessedEvent(Guid AuctionId, Guid LotId);