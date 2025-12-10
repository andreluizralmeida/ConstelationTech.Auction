using Auction.Domain.Interfaces;
using System.Text.Json;

namespace Auction.LotService.Infrastructure;

public class AuctionServiceClient : IAuctionService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AuctionServiceClient> _logger;

    public AuctionServiceClient(HttpClient httpClient, ILogger<AuctionServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<AuctionDto?> GetById(Guid auctionId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"/auctions/{auctionId}");

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Auction {auctionId} not found in AuctionService.");
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            var auction = JsonSerializer.Deserialize<AuctionDto>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return auction;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error fetching auction {auctionId} from AuctionService.");
            throw;
        }
    }
}
