using Auction.Domain.Interfaces;

namespace Auction.LotService.Services;

public class PartnerService : IPartnerService
{
    private readonly Dictionary<string, string> _partners = new();

    public void Register(string partnerId, string webhookUrl)
    {
        _partners[partnerId] = webhookUrl;

        Console.WriteLine($"Registered partner {partnerId} with webhook {webhookUrl}");
    }

    public Dictionary<string, string> GetAllPartners()
    {
        return new Dictionary<string, string>(_partners);
    }

    public void Clear()
    {
        _partners.Clear();
    }
}
