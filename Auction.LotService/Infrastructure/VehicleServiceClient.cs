using Auction.Domain.Entities.Vehicles;
using Auction.Domain.Interfaces;
using System.Text.Json;

namespace Auction.LotService.Infrastructure;

public class VehicleServiceClient : IVehicleService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<VehicleServiceClient> _logger;

    public VehicleServiceClient(HttpClient httpClient, ILogger<VehicleServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<Vehicle?> GetById(Guid vehicleId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/vehicles/{vehicleId}");

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Vehicle {vehicleId} not found in VehicleService.");
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            var vehicle = JsonSerializer.Deserialize<Vehicle>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return vehicle;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error fetching vehicle {vehicleId} from VehicleService.");
            throw;
        }
    }
}
