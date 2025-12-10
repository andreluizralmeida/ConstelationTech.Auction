namespace Auction.Domain.Interfaces;

public interface IPartnerService
{
    void Register(string partnerId, string webhookUrl);
    Dictionary<string, string> GetAllPartners();
}

