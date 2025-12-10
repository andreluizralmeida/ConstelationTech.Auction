using Auction.Domain.Entities;
using Auction.Domain.Interfaces;
using System.Text.Json;

namespace Auction.AuctionService.Infrastructure;

public class LotServiceClient : ILotService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<LotServiceClient> _logger;

    public LotServiceClient(HttpClient httpClient, ILogger<LotServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public IEnumerable<Guid> GetAllLotIds()
    {
        try
        {
            var response = _httpClient.GetAsync("/lots/ids").Result;
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to fetch lot IDs from LotService.");
                return Enumerable.Empty<Guid>();
            }

            var content = response.Content.ReadAsStringAsync().Result;
            var lotIds = JsonSerializer.Deserialize<List<Guid>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return lotIds ?? Enumerable.Empty<Guid>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching lot IDs from LotService.");
            return Enumerable.Empty<Guid>();
        }
    }

    public Lot GetLot(Guid lotId)
    {
        try
        {
            var response = _httpClient.GetAsync($"/lots/{lotId}").Result;
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Lot {lotId} not found in LotService.");
                throw new KeyNotFoundException($"Lot {lotId} not found.");
            }

            var content = response.Content.ReadAsStringAsync().Result;
            var lot = JsonSerializer.Deserialize<Lot>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return lot ?? throw new KeyNotFoundException($"Lot {lotId} not found.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error fetching lot {lotId} from LotService.");
            throw;
        }
    }
}
