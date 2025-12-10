namespace Auction.Domain.Enums;

public enum BidResult
{
    Success, 
    RejectedLow, 
    RejectedInactive, 
    RejectedEnded
}
