namespace Pacagroup.Ecommerce.Application.Interface.Infrastructure
{
    public interface IEventBus
    {
        void Publish<T>(T @event); //using '@' for refer message or event.
    }
}