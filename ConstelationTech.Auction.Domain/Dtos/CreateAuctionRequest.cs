namespace Auction.Domain.Dtos;

public record CreateAuctionRequest(DateTime StartTime, DateTime EndTime);