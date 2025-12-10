namespace Auction.Domain.Events;

public interface IPublishEndpoint
{
    Task Publish<T>(T message) where T : class;
}
