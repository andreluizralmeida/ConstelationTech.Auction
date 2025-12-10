using Auction.Domain.Entities;
using Auction.Domain.Enums;
using Auction.LotService.Services;

namespace Auction.LotService.Infrastructure;

public class BroadcastService(PartnerService partnerService) : IBroadcastService
{
    public async Task NotifyAuctionStateAsync(Guid auctionId, AuctionState state)
    {
        Console.WriteLine($"[BROADCAST] Auction {auctionId} State: {state}");
        
        await NotifyPartnersAsync(new
        {
            EventType = "AuctionStateChanged",
            AuctionId = auctionId,
            State = state.ToString(),
            Timestamp = DateTime.UtcNow
        });
    }

    public async Task NotifyNewBidAsync(Guid lotId, Bid bid)
    {
        Console.WriteLine($"[BROADCAST] Lot {lotId} New Bid: {bid.Amount} by {bid.Id}");
        
        await NotifyPartnersAsync(new
        {
            EventType = "NewBidPlaced",
            LotId = lotId,
            BidAmount = bid.Amount,
            BidderId = bid.Id,
            Timestamp = bid.Timestamp
        });
    }

    private async Task NotifyPartnersAsync(object payload)
    {
        var partners = partnerService.GetAllPartners();
        
        if (!partners.Any())
        {
            Console.WriteLine($"[BROADCAST] No partners registered for notifications.");
            return;
        }

        foreach (var partner in partners)
        {
            await SimulateWebhookCallAsync(partner.Key, partner.Value, payload);
        }
    }

    private Task SimulateWebhookCallAsync(string partnerId, string webhookUrl, object payload)
    {
        Console.WriteLine($"[BROADCAST] Simulating POST to partner '{partnerId}' at {webhookUrl}: {System.Text.Json.JsonSerializer.Serialize(payload)}");        
        
        return Task.CompletedTask;
    }
}
