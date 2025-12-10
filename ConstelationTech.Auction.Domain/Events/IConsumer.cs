namespace Auction.Domain.Events;

public interface IConsumer<T> where T : class
{   
    Task Consume(T message);
}