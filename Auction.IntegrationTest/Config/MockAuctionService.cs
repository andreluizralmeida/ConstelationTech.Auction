using Auction.Domain.Enums;
using Auction.Domain.Interfaces;

namespace Auction.IntegrationTest.Config;

public class MockAuctionService : IAuctionService
{
    private static readonly Dictionary<Guid, AuctionDto> _auctions = new();

    public Task<AuctionDto?> GetById(Guid auctionId)
    {
        if (_auctions.TryGetValue(auctionId, out var auction))
        {
            return Task.FromResult<AuctionDto?>(auction);
        }

        return Task.FromResult<AuctionDto?>(null);
    }

    public void AddAuction(AuctionDto auction)
    {
        _auctions[auction.Id] = auction;
    }

    public void UpdateAuctionState(Guid auctionId, AuctionState state)
    {
        if (_auctions.TryGetValue(auctionId, out var auction))
        {
            auction.State = state;
        }
    }

    public void Clear()
    {
        _auctions.Clear();
    }
}
