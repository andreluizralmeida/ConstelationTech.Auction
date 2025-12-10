# Distributed Car Auction System

Real-time car auction system built with .NET 8 microservices.

## Architecture

Three independent services:

- **AuctionService** (port 7244): Auction lifecycle
- **LotService** (port 7131): Lots and bidding
- **VehicleService** (port 7030): Vehicle catalog

Services communicate via HTTP/REST.

## CAP Theorem Trade-offs

### CP (Consistency + Partition) for Bids

A $1,100 bid can never overwrite a $1,000 bid. I use pessimistic locking:

```csharp
lock (lockObj)  // One lock per lot
{
    if (request.Amount <= lot.CurrentBidAmount)
        return BidResult.RejectedLow;
    
    lot.CurrentBidAmount = request.Amount;
}
```

Each lot has its own lock. Different lots process bids in parallel. Trade-off: threads wait, but consistency is guaranteed.

### AP (Availability + Partition) for Notifications

Notifications don't block bid processing:

```csharp
lock (lockObj)
{
    lot.CurrentBidAmount = newBid.Amount;
    
    // Fire-and-forget
    _ = _broadcastService.NotifyNewBidAsync(lot.Id, newBid);
    
    return BidResult.Success;
}
```

Bid is accepted immediately. Notification is eventual.

## Bid Consistency and Ordering

**Guarantees:**
1. Atomicity: Read-Check-Modify is atomic
2. Ordering: FIFO based on lock acquisition
3. Monotonic: CurrentBidAmount only increases

**Race prevention:**
```
Without lock:
T1: UserA reads $1000
T2: UserB reads $1000
T3: UserA writes $1100
T4: UserB writes $1050  ← BUG!

With lock:
T1: UserA acquires lock
T2: UserB waits
T3: UserA reads $1000
T4: UserA writes $1100
T5: UserA releases
T6: UserB reads $1100
T7: UserB rejects $1050
```

Tested with 1000 concurrent bids - always correct.

## Broadcast Approach

Fire-and-forget with eventual consistency:

```
PlaceBidAsync()
  ├─> [LOCK] Update bid
  └─> Fire: NotifyNewBidAsync()
         ↓
    BroadcastService
    └─> POST to each partner webhook
```

**Partner registration:**
```http
POST /api/partners/register
{ "partnerId": "partner-123", "webhookUrl": "https://partner.com/webhook" }
```

**Notifications:**
```json
{ "eventType": "NewBidPlaced", "lotId": "guid", "bidAmount": 1500.00 }
{ "eventType": "AuctionStateChanged", "auctionId": "guid", "state": "Active" }
```

**Trade-offs:**  
✅ Doesn't block bids  
✅ Partners can be offline  
⚠️ No guaranteed delivery  
⚠️ Can arrive out of order

## Running

```bash
# Start services
cd Auction.AuctionService && dotnet run  # port 7244
cd Auction.LotService && dotnet run      # port 7131
cd Auction.VehicleService && dotnet run  # port 7030

# Run tests
dotnet test Auction.IntegrationTest/Auction.IntegrationTest.csproj
```

## Usage

```http
POST /vehicles { "type": "Sedan", "make": "Toyota", "model": "Corolla" }
POST /auctions { "startTime": "2024-12-20T10:00:00Z", "endTime": "..." }
POST /auctions/{id}/start
POST /lots { "auctionId": "{id}", "vehicleId": "{id}" }
POST /lots/bid { "lotId": "{id}", "bidderId": "{id}", "amount": 15000 }
POST /auctions/{id}/close
GET /lots/{id}/winner
```

## Design Decisions

**Shared Domain Project:** For the 4h challenge, entities/interfaces are shared across services. Production would have separate domain models per service (bounded contexts) with DTOs for communication to avoid coupling.
**In-Memory:** Focus on concurrency. Production would use SQL + Redis.  
**Singleton:** Shared state simulates DB. With real DB, would be Scoped.  
**HTTP:** Simpler to debug.