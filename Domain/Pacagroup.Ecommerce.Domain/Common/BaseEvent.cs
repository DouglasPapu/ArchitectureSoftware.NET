namespace Pacagroup.Ecommerce.Domain.Common
{
    public abstract class BaseEvent
    {
        protected BaseEvent()
        {
            MessageId = Guid.NewGuid();
            PublishTime = DateTime.UtcNow;
        }

        public Guid MessageId { get; set;}

        public DateTime PublishTime { get; set; }


    }
}