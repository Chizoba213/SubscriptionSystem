namespace SubscriptionSystem.Domain.Interfaces.IServices;

public interface ILog
{
    void Write(string Method, string Message);

}
