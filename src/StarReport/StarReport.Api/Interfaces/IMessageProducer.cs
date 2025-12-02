namespace StarReport.Api.Interfaces
{
    public interface IMessageProducer
    {
        void SendMessage<T>(T message);

    }
}
