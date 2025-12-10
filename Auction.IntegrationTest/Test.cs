using Auction.AuctionService.Services;
using Auction.Domain.Dtos;
using Auction.Domain.Entities.Vehicles;
using Auction.Domain.Enums;
using Auction.Domain.Interfaces;
using Auction.IntegrationTest.Config;
using Auction.LotService.Infrastructure;
using Auction.LotService.Services;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;

public class AuctionIntegrationTests
{
    private readonly ServiceProvider _serviceProvider;
    private readonly AuctionService _auctionService;
    private readonly LotService _lotService;
    private readonly IBroadcastService _broadcastService;
    private readonly MockVehicleService _vehicleService;
    private readonly MockAuctionService _mockAuctionService;

    public AuctionIntegrationTests()
    {
        _serviceProvider = TestServiceConfiguration.ConfigureServices();
        
        _auctionService = _serviceProvider.GetRequiredService<AuctionService>();
        _lotService = _serviceProvider.GetRequiredService<LotService>();
        _broadcastService = _serviceProvider.GetRequiredService<IBroadcastService>();
        _vehicleService = _serviceProvider.GetRequiredService<IVehicleService>() as MockVehicleService ?? new MockVehicleService();
        _mockAuctionService = _serviceProvider.GetRequiredService<IAuctionService>() as MockAuctionService ?? new MockAuctionService();
    }

    private void ClearMocks()
    {
        (_broadcastService as MockBroadcastService)?.Clear();
        _vehicleService.Clear();
        _mockAuctionService.Clear();
    }

    //Verifies correct winner and bid integrity
    //Places bids
    [Fact]
    public async Task PlaceBidAsync_ShouldHandleRaceConditionAndEnsureConsistency()
    {
        // Arrange
        ClearMocks();
        var vehicle = new Sedan { Id = Guid.NewGuid(), Make = "Test", Model = "Car", Year = 2024 };
        _vehicleService.AddVehicle(vehicle);

        var auction = await _auctionService.CreateAuctionAsync(new CreateAuctionRequest(DateTime.Now.AddDays(1), DateTime.Now.AddDays(2)));
        await _auctionService.StartAuctionAsync(auction.Id);
        
        _mockAuctionService.AddAuction(new AuctionDto 
        { 
            Id = auction.Id, 
            State = AuctionState.Active,
            StartTime = auction.StartTime,
            EndTime = auction.EndTime
        });

        var lot = await _lotService.CreateLotAsync(auction.Id, vehicle.Id);
        var lotId = lot.Id;

        const int totalBids = 1000;
        var tasks = new List<Task>();

        // Act
        for (int i = 1; i <= totalBids; i++)
        {
            var request = new BidRequest
            {
                LotId = lotId,
                BidderId = Guid.NewGuid(),
                Amount = 1000 + i
            };

            tasks.Add(_lotService.PlaceBidAsync(request));
        }

        await Task.WhenAll(tasks);        

        // Assert
        var finalHighestBid = _lotService.GetHighestBid(lotId);
        decimal expectedFinalBid = 1000 + totalBids;
        finalHighestBid.Should().Be(expectedFinalBid);
    }

    //Creates a complete auction structure
    //Transition auction states
    [Fact]
    public async Task CloseAuctionAsync_ShouldResultInEndedState_OnSagaSuccess()
    {
        // Arrange
        ClearMocks();
        SagaTestControl.ForceSuccess = true;
        var vehicle = new Sedan { Id = Guid.NewGuid(), Make = "Test", Model = "Car", Year = 2024 };
        _vehicleService.AddVehicle(vehicle);

        var auction = await _auctionService.CreateAuctionAsync(new CreateAuctionRequest(DateTime.Now.AddDays(1), DateTime.Now.AddDays(2)));

        _auctionService.GetAuction(auction.Id).State.Should().Be(AuctionState.Created);

        await _auctionService.StartAuctionAsync(auction.Id);
        
        _mockAuctionService.AddAuction(new AuctionDto 
        { 
            Id = auction.Id, 
            State = AuctionState.Active,
            StartTime = auction.StartTime,
            EndTime = auction.EndTime
        });

        var lot = await _lotService.CreateLotAsync(auction.Id, vehicle.Id);

        _auctionService.GetAuction(auction.Id).State.Should().Be(AuctionState.Active);

        await _lotService.PlaceBidAsync(new BidRequest { LotId = lot.Id, BidderId = Guid.NewGuid(), Amount = 1500 });

        // Act
        await _auctionService.CloseAuctionAsync(auction.Id);

        await Task.Delay(200);

        // Assert
        var finalAuction = _auctionService.GetAuction(auction.Id);
        finalAuction.State.Should().Be(AuctionState.Ended);
    }

    //Creates a complete auction structure
    //Transition auction states
    [Fact]
    public async Task CloseAuctionAsync_ShouldResultInActiveState_OnSagaCompensation()
    {
        // Arrange
        ClearMocks();
        SagaTestControl.ForceSuccess = false;
        var vehicle = new Sedan { Id = Guid.NewGuid(), Make = "Test", Model = "Car", Year = 2024 };
        _vehicleService.AddVehicle(vehicle);

        var auction = await _auctionService.CreateAuctionAsync(new CreateAuctionRequest(DateTime.Now.AddDays(1), DateTime.Now.AddDays(2)));

        _auctionService.GetAuction(auction.Id).State.Should().Be(AuctionState.Created);

        await _auctionService.StartAuctionAsync(auction.Id);
        
        _mockAuctionService.AddAuction(new AuctionDto 
        { 
            Id = auction.Id, 
            State = AuctionState.Active,
            StartTime = auction.StartTime,
            EndTime = auction.EndTime
        });

        var lot = await _lotService.CreateLotAsync(auction.Id, vehicle.Id);

        _auctionService.GetAuction(auction.Id).State.Should().Be(AuctionState.Active);

        await _lotService.PlaceBidAsync(new BidRequest { LotId = lot.Id, BidderId = Guid.NewGuid(), Amount = 1500 });

        // Act
        await _auctionService.CloseAuctionAsync(auction.Id);        

        await Task.Delay(200);

        // Assert
        var finalAuction = _auctionService.GetAuction(auction.Id);
        finalAuction.State.Should().Be(AuctionState.Active);
    }

    //Partner notifications
    [Fact]
    public async Task PlaceBidAsync_ShouldNotifyExternalPartners()
    {
        // Arrange
        ClearMocks();

        var vehicle = new Sedan { Id = Guid.NewGuid(), Make = "Test", Model = "Car", Year = 2024 };
        _vehicleService.AddVehicle(vehicle);

        var auction = await _auctionService.CreateAuctionAsync(new CreateAuctionRequest(DateTime.Now.AddDays(1), DateTime.Now.AddDays(2)));
        await _auctionService.StartAuctionAsync(auction.Id);
        
        _mockAuctionService.AddAuction(new AuctionDto 
        { 
            Id = auction.Id, 
            State = AuctionState.Active,
            StartTime = auction.StartTime,
            EndTime = auction.EndTime
        });

        var lot = await _lotService.CreateLotAsync(auction.Id, vehicle.Id);

        // Act
        await _lotService.PlaceBidAsync(new BidRequest 
        { 
            LotId = lot.Id, 
            BidderId = Guid.NewGuid(), 
            Amount = 1500 
        });

        await Task.Delay(50);

        // Assert
        var mockBroadcast = _broadcastService as MockBroadcastService;
        mockBroadcast.Should().NotBeNull();
        mockBroadcast!.BidNotifications.Should().HaveCountGreaterThan(0);
        mockBroadcast.BidNotifications.Should().Contain(n => n.LotId == lot.Id && n.Bid.Amount == 1500);
    }

    //Partner notifications - Auction state transitions
    [Fact]
    public async Task AuctionStateTransitions_ShouldNotifyExternalPartners()
    {
        // Arrange
        ClearMocks();
        SagaTestControl.ForceSuccess = true;

        var vehicle = new Sedan { Id = Guid.NewGuid(), Make = "Test", Model = "Car", Year = 2024 };
        _vehicleService.AddVehicle(vehicle);

        var auction = await _auctionService.CreateAuctionAsync(new CreateAuctionRequest(DateTime.Now.AddDays(1), DateTime.Now.AddDays(2)));
        await _auctionService.StartAuctionAsync(auction.Id);
        
        _mockAuctionService.AddAuction(new AuctionDto 
        { 
            Id = auction.Id, 
            State = AuctionState.Active,
            StartTime = auction.StartTime,
            EndTime = auction.EndTime
        });

        var lot = await _lotService.CreateLotAsync(auction.Id, vehicle.Id);

        // Act
        await _lotService.PlaceBidAsync(new BidRequest { LotId = lot.Id, BidderId = Guid.NewGuid(), Amount = 1500 });
        await _auctionService.CloseAuctionAsync(auction.Id);
        await Task.Delay(50);

        // Assert
        var mockBroadcast = _broadcastService as MockBroadcastService;
        mockBroadcast.Should().NotBeNull();
        mockBroadcast!.AuctionStateNotifications.Should().HaveCountGreaterThan(0);
        mockBroadcast.AuctionStateNotifications.Should().Contain(n => 
            n.AuctionId == auction.Id && n.State == AuctionState.Active);
    }

    //Validates that lot cannot be created when auction is not active
    [Fact]
    public async Task CreateLotAsync_ShouldThrowException_WhenAuctionIsNotActive()
    {
        // Arrange
        ClearMocks();
        var vehicle = new Sedan { Id = Guid.NewGuid(), Make = "Test", Model = "Car", Year = 2024 };
        _vehicleService.AddVehicle(vehicle);

        var auction = await _auctionService.CreateAuctionAsync(new CreateAuctionRequest(DateTime.Now.AddDays(1), DateTime.Now.AddDays(2)));
        
        _mockAuctionService.AddAuction(new AuctionDto 
        { 
            Id = auction.Id, 
            State = AuctionState.Created,
            StartTime = auction.StartTime,
            EndTime = auction.EndTime
        });

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _lotService.CreateLotAsync(auction.Id, vehicle.Id)
        );

        exception.Message.Should().Contain("Auction must be in Active state");
        exception.Message.Should().Contain("Created");
    }
}