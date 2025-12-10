namespace Auction.Domain.Dtos;

public class PartnerRegistrationRequest
{
    public string PartnerId { get; set; } = string.Empty;
    public string WebhookUrl { get; set; } = string.Empty;
}
