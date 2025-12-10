using Auction.Domain.Dtos;
using Auction.Domain.Enums;
using Auction.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Auction.LotService.Controllers;

[ApiController]
[Route("[controller]")]
public class LotsController(Services.LotService lotService) : ControllerBase
{

    [HttpPost]
    public async Task<IActionResult> CreateLot([FromBody] CreateLotRequest request)
    {
        try
        {
            var lot = await lotService.CreateLotAsync(request.AuctionId, request.VehicleId);

            return CreatedAtAction(nameof(GetHighestBid), new { lotId = lot.Id }, lot);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }        
    }    
    
    [HttpPost("bid")]
    public async Task<IActionResult> PlaceBid([FromBody] BidRequest request)
    {
        var result = await lotService.PlaceBidAsync(request);

        return result switch
        {
            BidResult.Success => Ok(new { message = "Bid accepted." }),
            BidResult.RejectedLow => BadRequest(new { message = "Bid rejected. Amount is too low." }),
            BidResult.RejectedInactive => NotFound(new { message = "Lot not found or inactive." }),
            _ => StatusCode(500, "An unexpected error occurred.")
        };
    }
    
    [HttpGet("{lotId}/highest-bid")]
    public IActionResult GetHighestBid(Guid lotId)
    {
        try
        {
            var amount = lotService.GetHighestBid(lotId);
            return Ok(new { lotId, highestBid = amount });
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Lot not found.");
        }
    }
    
    [HttpGet("{lotId}/winner")]
    public IActionResult GetWinner(Guid lotId)
    {
        try
        {
            var winnerId = lotService.GetWinner(lotId);

            return Ok(new { lotId, winnerId });
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Lot not found.");
        }
        catch (InvalidOperationException)
        {
            return Ok(new { lotId, winnerId = (Guid?)null, message = "Auction is not closed or no bids placed." });
        }
    }

    [HttpGet("ids")]
    public IActionResult GetAllLotIds()
    {
        var lotIds = lotService.GetAllLotIds();
        return Ok(lotIds);
    }

    [HttpGet("{lotId}")]
    public IActionResult GetLot(Guid lotId)
    {
        try
        {
            var lot = lotService.GetLot(lotId);
            return Ok(lot);
        }
        catch (KeyNotFoundException)
        {
            return NotFound("Lot not found.");
        }
    }
}