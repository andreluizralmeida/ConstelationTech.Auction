namespace Auction.Domain.Dtos;

public class ExternalBidRequest
{
    public string PartnerId { get; set; } = string.Empty;
    public Guid LotId { get; set; }
    public decimal Amount { get; set; }
}
