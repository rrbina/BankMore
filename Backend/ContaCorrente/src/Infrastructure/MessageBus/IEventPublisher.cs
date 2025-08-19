namespace Infrastructure.MessageBus
{
    public interface IEventPublisher
    {
        Task PublishAsync<T>(T @event);
    }
}
