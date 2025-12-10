namespace Auction.Domain.Events;

public record LotWinnerFinalizedEvent(
    Guid AuctionId,
    Guid LotId,
    Guid WinnerId,
    decimal WinningAmount);
