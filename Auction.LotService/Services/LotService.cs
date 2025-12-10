using Auction.Domain.Dtos;
using Auction.Domain.Entities;
using Auction.Domain.Entities.Vehicles;
using Auction.Domain.Enums;
using Auction.Domain.Interfaces;
using Auction.LotService.Infrastructure;

namespace Auction.LotService.Services;

public class LotService : ILotService
{
    private readonly IBroadcastService _broadcastService;
    private readonly IVehicleService _vehicleService;
    private readonly IAuctionService _auctionService;
    
    private readonly Dictionary<Guid, Lot> Lots = new();
    private readonly Dictionary<Guid, object> LotLocks = new();

    public LotService(
        IBroadcastService broadcastService, 
        IVehicleService vehicleService,
        IAuctionService auctionService)
    {
        _broadcastService = broadcastService;
        _vehicleService = vehicleService;
        _auctionService = auctionService;
    }
    
    public async Task<Lot> CreateLotAsync(Guid auctionId, Guid vehicleId)
    {
        await ValidateAuction(auctionId);

        var vehicle = await GetVehicleById(vehicleId);

        var lot = new Lot 
        { 
            Id = Guid.NewGuid(), 
            AuctionId = auctionId, 
            Vehicle = vehicle 
        };

        Lots.Add(lot.Id, lot);        
        LotLocks.Add(lot.Id, new object());
        Console.WriteLine($"[LotService] Lot {lot.Id} created. Lock initialized.");

        return lot;
    }

    private async Task ValidateAuction(Guid auctionId)
    {
        var auction = await _auctionService.GetById(auctionId);

        if (auction == null)
        {
            throw new KeyNotFoundException($"Auction with ID {auctionId} not found.");
        }

        if (auction.State != AuctionState.Active)
        {
            throw new InvalidOperationException($"Cannot create lot. Auction must be in Active state. Current state: {auction.State}");
        }
    }

    private async Task<Vehicle> GetVehicleById(Guid vehicleId)
    {
        var vehicle = await _vehicleService.GetById(vehicleId);

        if (vehicle == null)
        {
            throw new KeyNotFoundException($"Vehicle with ID {vehicleId} not found.");
        }

        return vehicle;
    }
    
    public Lot GetLot(Guid lotId)
    {
        if (Lots.TryGetValue(lotId, out var lot))
        {
            return lot;
        }

        throw new KeyNotFoundException($"Lot with ID {lotId} not found.");
    }
    
    public Task<BidResult> PlaceBidAsync(BidRequest request)
    {
        if (!LotLocks.TryGetValue(request.LotId, out var lockObj))
        {
            return Task.FromResult(BidResult.RejectedInactive);
        }
        
        lock (lockObj)
        {
            var lot = GetLot(request.LotId);

            if (request.Amount <= lot.CurrentBidAmount)
            {
                return Task.FromResult(BidResult.RejectedLow);
            }
            
            var newBid = new Bid
            {
                Id = request.BidderId,
                Amount = request.Amount,
                Timestamp = DateTime.UtcNow
            };

            lot.CurrentBidAmount = newBid.Amount;
            lot.LatestBid = newBid;
            lot.WinningBidderId = newBid.Id;
            
            _ = _broadcastService.NotifyNewBidAsync(lot.Id, newBid);

            return Task.FromResult(BidResult.Success);
        }       
    }
    
    public decimal GetHighestBid(Guid lotId)
    {
        var lot = GetLot(lotId);
        return lot.CurrentBidAmount;
    }
    
    public Guid GetWinner(Guid lotId)
    {
        var lot = GetLot(lotId);

        if (lot.WinningBidderId == null)
            throw new InvalidOperationException("No winner determined yet.");

        return lot.WinningBidderId.Value;
    }

    public IEnumerable<Guid> GetAllLotIds()
    {
        return Lots.Keys;
    }
}