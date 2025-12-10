using Auction.Domain.Events;

namespace Auction.AuctionService.Infrastructure;

public class InMemoryEventDispatcher : IPublishEndpoint
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<Type, List<Type>> _consumerMappings;

    public InMemoryEventDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        _consumerMappings = new Dictionary<Type, List<Type>>();
    }
    
    public void RegisterConsumer<TEvent, TConsumer>()
        where TEvent : class
        where TConsumer : IConsumer<TEvent>
    {
        if (!_consumerMappings.ContainsKey(typeof(TEvent)))
        {
            _consumerMappings[typeof(TEvent)] = new List<Type>();
        }

        _consumerMappings[typeof(TEvent)].Add(typeof(TConsumer));
    }

    public async Task Publish<T>(T message) where T : class
    {
        var eventType = typeof(T);

        if (_consumerMappings.TryGetValue(eventType, out var consumerTypes))
        {
            foreach (var consumerType in consumerTypes)
            {                
                using var scope = _serviceProvider.CreateScope();
                var consumer = scope.ServiceProvider.GetService(consumerType);

                if (consumer is IConsumer<T> typedConsumer)
                {
                    await Task.Run(() => typedConsumer.Consume(message));
                }
            }
        }
    }
}