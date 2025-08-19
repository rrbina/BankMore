namespace BankMore.Events.MessageBus
{
    public interface IEventPublisher
    {
        Task PublishAsync<T>(T @event);
    }
}
