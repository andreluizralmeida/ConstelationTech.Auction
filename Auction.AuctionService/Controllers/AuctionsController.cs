using Auction.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Auction.AuctionService.Controllers;

[ApiController]
[Route("[controller]")]
public class AuctionsController(Services.AuctionService auctionService) : ControllerBase
{
    [HttpPost]    
    public async Task<IActionResult> CreateAuction([FromBody] CreateAuctionRequest request)
    {
        if (request.StartTime >= request.EndTime)
        {
            return BadRequest("StartTime must be lower than EndTime.");
        }

        var auction = await auctionService.CreateAuctionAsync(request);
        
        return CreatedAtAction(nameof(GetAuctionById), new { auctionId = auction.Id }, auction);
    }

    [HttpPost("{auctionId}/start")]
    public async Task<IActionResult> StartAuction(Guid auctionId)
    {
        try
        {
            await auctionService.StartAuctionAsync(auctionId);

            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Auction ID {auctionId} not found.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpPost("{auctionId}/close")]
    public async Task<IActionResult> CloseAuction(Guid auctionId)
    {
        try
        {            
            await auctionService.CloseAuctionAsync(auctionId);
            
            return Accepted(new { Message = "Auction closure initiated (SAGA started)." });
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Auction ID {auctionId} not found.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [HttpGet("{auctionId}")]
    [ProducesResponseType(typeof(Auction.Domain.Entities.Auction), 200)]
    [ProducesResponseType(404)]
    public IActionResult GetAuctionById(Guid auctionId)
    {
        try
        {
            var auction = auctionService.GetAuction(auctionId);
            return Ok(auction);
        }
        catch (KeyNotFoundException)
        {
            return NotFound($"Auction ID {auctionId} not found.");
        }
    }
}