namespace Auction.Domain.Dtos;

public class CreateLotRequest
{
    public Guid AuctionId { get; set; }
    public Guid VehicleId { get; set; }
}