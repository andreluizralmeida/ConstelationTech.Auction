using Auction.Domain.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Auction.AuctionService.Controllers;

[ApiController]
[Route("[controller]")]
public class VehiclesController(VehicleService vehicleService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateVehicleRequest request)
    {
        if (string.IsNullOrEmpty(request.Type))
        {
            return BadRequest("Vehicle Type is required.");
        }

        var vehicle = await vehicleService.CreateVehicleAsync(request);

        return CreatedAtAction(nameof(GetById), new { id = vehicle.Id }, vehicle);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var vehicle = await vehicleService.GetById(id);

        if (vehicle is null)
        {
            return NotFound();
        }

        return Ok(vehicle);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] VehicleSearchFilter filter)
    {
        var results = await vehicleService.SearchAsync(filter);

        return Ok(results);
    }
}