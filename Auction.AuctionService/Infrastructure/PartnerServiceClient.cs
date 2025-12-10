using Auction.Domain.Interfaces;
using System.Text.Json;

namespace Auction.AuctionService.Infrastructure;

public class PartnerServiceClient : IPartnerService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PartnerServiceClient> _logger;

    public PartnerServiceClient(HttpClient httpClient, ILogger<PartnerServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public void Register(string partnerId, string webhookUrl)
    {
        try
        {
            var request = new
            {
                PartnerId = partnerId,
                WebhookUrl = webhookUrl
            };

            var content = new StringContent(
                JsonSerializer.Serialize(request),
                System.Text.Encoding.UTF8,
                "application/json"
            );

            var response = _httpClient.PostAsync("/api/partners/register", content).Result;

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning($"Failed to register partner {partnerId} in LotService.");
            }
            else
            {
                _logger.LogInformation($"Partner {partnerId} registered successfully.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error registering partner {partnerId} in LotService.");
        }
    }

    public Dictionary<string, string> GetAllPartners()
    {
        try
        {
            var response = _httpClient.GetAsync("/api/partners/registered").Result;

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Failed to fetch registered partners from LotService.");
                return new Dictionary<string, string>();
            }

            var content = response.Content.ReadAsStringAsync().Result;
            var partners = JsonSerializer.Deserialize<Dictionary<string, string>>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return partners ?? new Dictionary<string, string>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching registered partners from LotService.");
            return new Dictionary<string, string>();
        }
    }
}
