using Auction.Domain.Dtos;
using Auction.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Auction.LotService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PartnersController(Services.LotService lotService, Services.PartnerService partnerService) : ControllerBase
{
    [HttpPost("bids")]
    public async Task<IActionResult> PlaceExternalBid([FromBody] ExternalBidRequest request)
    {
        if (string.IsNullOrEmpty(request.PartnerId))
        {
            return BadRequest(new { message = "Partner ID is required." });
        }

        var bidRequest = new BidRequest
        {
            LotId = request.LotId,
            BidderId = Guid.NewGuid(),
            Amount = request.Amount
        };

        var result = await lotService.PlaceBidAsync(bidRequest);

        return result switch
        {
            BidResult.Success => Ok(new 
            { 
                message = "Bid accepted from external partner.",
                partnerId = request.PartnerId,
                lotId = request.LotId,
                amount = request.Amount
            }),
            BidResult.RejectedLow => BadRequest(new { message = "Bid rejected. Amount is too low." }),
            BidResult.RejectedInactive => NotFound(new { message = "Lot not found or inactive." }),
            _ => StatusCode(500, "An unexpected error occurred.")
        };
    }

    [HttpPost("register")]
    public IActionResult RegisterPartner([FromBody] PartnerRegistrationRequest request)
    {
        if (string.IsNullOrEmpty(request.PartnerId))
        {
            return BadRequest(new { message = "Partner ID is required." });
        }

        if (string.IsNullOrEmpty(request.WebhookUrl))
        {
            return BadRequest(new { message = "Webhook URL is required." });
        }

        partnerService.Register(request.PartnerId, request.WebhookUrl);

        return Ok(new 
        { 
            message = "Partner registered successfully.",
            partnerId = request.PartnerId,
            webhookUrl = request.WebhookUrl
        });
    }

    [HttpGet("registered")]
    [ProducesResponseType(200)]
    public IActionResult GetRegisteredPartners()
    {
        var partners = partnerService.GetAllPartners();

        return Ok(partners);
    }
}


