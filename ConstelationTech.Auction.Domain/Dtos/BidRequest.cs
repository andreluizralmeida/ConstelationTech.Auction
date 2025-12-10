namespace Auction.Domain.Dtos;

public class BidRequest
{
    public Guid LotId { get; set; }
    public decimal Amount { get; set; }
    public Guid UserId { get; set; }
    public Guid BidderId { get; set; }
}
